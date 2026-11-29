using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal sealed class YearlyActivityReader : ObjectReader<YearlyActivity> {

  public static readonly YearlyActivityReader Instance = new();

  protected override YearlyActivity ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    int? listenCount = null;
    int? year = null;
    Dictionary<string, object?>? rest = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "listen_count":
            listenCount = reader.GetInt32();
            break;
          case "year":
            year = reader.GetInt32();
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
    return new YearlyActivity {
      ListenCount = listenCount ?? throw new MissingProperty("listen_count"),
      UnhandledProperties = rest,
      Year = year ?? throw new MissingProperty("year"),
    };
  }

}
