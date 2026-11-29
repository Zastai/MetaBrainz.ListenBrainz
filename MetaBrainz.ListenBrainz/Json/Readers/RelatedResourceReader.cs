using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal sealed class RelatedResourceReader : ObjectReader<RelatedResource> {

  public static readonly RelatedResourceReader Instance = new();

  protected override RelatedResource ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    Uri? location = null;
    string? type = null;
    Dictionary<string, object?>? rest = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "type":
            type = reader.GetString();
            break;
          case "url":
            location = reader.GetUri();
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
    return new RelatedResource {
      Location = location ?? throw new JsonException("Required resource location not found."),
      Type = type ?? throw new JsonException("Required resource relation type not found."),
      UnhandledProperties = rest,
    };
  }

}
