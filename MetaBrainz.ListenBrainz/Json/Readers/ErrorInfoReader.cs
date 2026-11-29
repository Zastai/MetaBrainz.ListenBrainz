using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal sealed class ErrorInfoReader : ObjectReader<ErrorInfo> {

  public static readonly ErrorInfoReader Instance = new();

  protected override ErrorInfo ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    int? code = null;
    string? error = null;
    Dictionary<string, object?>? rest = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "code":
            code = reader.GetInt32();
            break;
          case "error":
            error = reader.GetString();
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
    return new ErrorInfo {
      Code = code ?? throw new MissingProperty("code"),
      Error = error ?? throw new MissingProperty("error"),
      UnhandledProperties = rest,
    };
  }

}
