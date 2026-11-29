using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Interfaces;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal class ListenReader : ObjectReader<Listen> {

  public static readonly ListenReader Instance = new();

  protected override Listen ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    long? inserted = null;
    Guid? msid = null;
    ITrackInfo? track = null;
    string? user = null;
    long? listened = null;
    Dictionary<string, object?>? rest = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "inserted_at":
            inserted = reader.GetOptionalInt64();
            break;
          case "listened_at":
            listened = reader.GetOptionalInt64();
            break;
          case "recording_msid":
            msid = reader.GetGuid();
            break;
          case "track_metadata":
            track = reader.GetObject(TrackInfoReader.Instance, options);
            break;
          case "user_name":
            user = reader.GetString();
            break;
          default:
            rest ??= [ ];
            rest[prop] = reader.GetOptionalObject(options);
            break;
        }
      }
      catch (Exception e) {
        throw new FailedProperty(prop, e);
      }
      reader.Read();
    }
    if (inserted is null) {
      throw new MissingProperty("inserted_at");
    }
    if (listened is null) {
      throw new MissingProperty("listened_at");
    }
    return new Listen {
      InsertedAt = DateTimeOffset.FromUnixTimeSeconds(inserted.Value),
      ListenedAt = DateTimeOffset.FromUnixTimeSeconds(listened.Value),
      MessyRecordingId = msid ?? throw new MissingProperty("recording_msid"),
      Track = track ?? throw new MissingProperty("track_metadata"),
      UnhandledProperties = rest,
      User = user ?? throw new MissingProperty("user_name"),
    };
  }

}
