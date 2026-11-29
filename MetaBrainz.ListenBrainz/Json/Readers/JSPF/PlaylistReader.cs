using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Interfaces.JSPF;
using MetaBrainz.ListenBrainz.Objects.JSPF;

namespace MetaBrainz.ListenBrainz.Json.Readers.JSPF;

internal class PlaylistReader : ObjectReader<Playlist> {

  private static readonly Uri ExtensionDataUri = new("https://musicbrainz.org/doc/jspf#playlist");

  public static readonly PlaylistReader Instance = new();

  protected override Playlist ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    Dictionary<string, object?>? rest = null;
    // skip properties before the 'playlist' envelope (even though we do not expect any)
    while (reader.TokenType != JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      if (prop is "playlist") {
        break;
      }
      try {
        reader.Read();
        rest ??= [ ];
        rest[$"playlist-wrapper:{prop}"] = reader.GetOptionalObject(options);
      }
      catch (Exception e) {
        throw new JsonException($"Failed to deserialize the '{prop}' property.", e);
      }
      reader.Read();
    }
    if (reader.TokenType != JsonTokenType.PropertyName || reader.GetPropertyName() is not "playlist") {
      throw new JsonException("Expected playlist envelope not found.");
    }
    reader.Read();
    if (reader.TokenType != JsonTokenType.StartObject) {
      throw new JsonException("Expected start of playlist data not found.");
    }
    reader.Read();
    var result = PlaylistReader.ReadPlaylistData(ref reader, options, ref rest);
    if (reader.TokenType != JsonTokenType.EndObject) {
      throw new JsonException($"Expected end of playlist data not found (current token: {reader.TokenType}).");
    }
    reader.Read();
    // skip properties after the 'playlist' envelope (even though we do not expect any)
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        rest ??= [ ];
        rest[$"playlist-wrapper:{prop}"] = reader.GetOptionalObject(options);
      }
      catch (Exception e) {
        throw new JsonException($"Failed to deserialize the '{prop}' property.", e);
      }
      reader.Read();
    }
    return result;
  }

  private static Playlist ReadPlaylistData(ref Utf8JsonReader reader, JsonSerializerOptions options,
                                       ref Dictionary<string, object?>? rest) {
    string? annotation = null;
    IReadOnlyList<INamedUri>? attribution = null;
    DateTimeOffset? date = null;
    string? creator = null;
    IReadOnlyDictionary<Uri, IReadOnlyList<object?>?>? extensions = null;
    Uri? identifier = null;
    Uri? image = null;
    Uri? info = null;
    Uri? license = null;
    IReadOnlyList<ILink>? links = null;
    Uri? location = null;
    IReadOnlyList<IMeta>? meta = null;
    IMusicBrainzPlaylist? musicBrainz = null;
    string? title = null;
    IReadOnlyList<ITrack>? tracks = null;
    Dictionary<Uri, Helpers.ReadExtensionData> knownExtensions = new() {
      { PlaylistReader.ExtensionDataUri, ReadExtensionData },
    };
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "annotation":
            annotation = reader.GetString();
            break;
          case "attribution":
            attribution = reader.ReadList(NamedUriReader.Instance, options);
            break;
          case "creator":
            creator = reader.GetString();
            break;
          case "date":
            date = reader.GetDateTimeOffset();
            break;
          case "extension":
            extensions = reader.ReadExtensions(options, knownExtensions);
            break;
          case "identifier":
            identifier = reader.GetOptionalUri();
            break;
          case "image":
            image = reader.GetOptionalUri();
            break;
          case "info":
            info = reader.GetOptionalUri();
            break;
          case "license":
            license = reader.GetOptionalUri();
            break;
          case "link":
            links = reader.ReadList(LinkReader.Instance, options);
            break;
          case "location":
            location = reader.GetOptionalUri();
            break;
          case "meta":
            meta = reader.ReadList(MetaReader.Instance, options);
            break;
          case "title":
            title = reader.GetString();
            break;
          case "track":
            tracks = reader.ReadList(TrackReader.Instance, options);
            break;
          default:
            rest ??= [ ];
            rest[prop] = reader.GetOptionalObject(options);
            break;
        }
      }
      catch (Exception e) {
        throw new JsonException($"Failed to deserialize the '{prop}' property.", e);
      }
      reader.Read();
    }
    return new Playlist {
      Annotation = annotation,
      Attribution = attribution,
      Date = date,
      Creator = creator,
      Extensions = extensions,
      Identifier = identifier,
      Image = image,
      Info = info,
      License = license,
      Links = links,
      Location = location,
      Metadata = meta,
      MusicBrainz = musicBrainz,
      Title = title,
      Tracks = tracks ?? [ ],
      UnhandledProperties = rest,
    };

    bool ReadExtensionData(ref Utf8JsonReader r, JsonSerializerOptions o) {
      musicBrainz = r.GetOptionalObject(MusicBrainzPlaylistReader.Instance, o);
      return true;
    }
  }

}
