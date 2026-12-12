using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal sealed class SimpleResultReader : ObjectReader<SimpleResult> {

  public static readonly SimpleResultReader Instance = new();

  protected override SimpleResult ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    bool? success = null;
    Dictionary<string, object?>? rest = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "success":
            success = reader.GetBoolean();
            break;
          default:
            rest ??= [];
            rest[prop] = reader.GetOptionalObject(options);
            break;
        }
      }
      catch (Exception e) {
        throw new FailedProperty(prop, e);
      }
      reader.Read();
    }
    return new SimpleResult {
      Success = success ?? throw new MissingProperty("success"),
      UnhandledProperties = rest,
    };
  }

}
