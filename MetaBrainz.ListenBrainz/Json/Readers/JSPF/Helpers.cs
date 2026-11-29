using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;

namespace MetaBrainz.ListenBrainz.Json.Readers.JSPF;

using ExtensionData = IReadOnlyDictionary<Uri, IReadOnlyList<object?>?>;

internal static class Helpers {

  public delegate bool ReadExtensionData(ref Utf8JsonReader reader, JsonSerializerOptions options);

  public static ExtensionData? ReadExtensions(this ref Utf8JsonReader reader, JsonSerializerOptions options,
                                              IReadOnlyDictionary<Uri, ReadExtensionData>? knownExtensions = null) {
    if (reader.TokenType == JsonTokenType.Null) {
      return null;
    }
    if (reader.TokenType != JsonTokenType.StartObject) {
      throw new MissingStartOfObject("extension");
    }
    reader.Read();
    Dictionary<Uri, IReadOnlyList<object?>?>? extensions = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        if (!Uri.TryCreate(prop, UriKind.Absolute, out var id)) {
          throw new JsonException($"The extension application identifier ({prop}) is not a valid URI.");
        }
        reader.Read();
        if (knownExtensions is not null && knownExtensions.TryGetValue(id, out var readExtensionData)) {
          if (readExtensionData.Invoke(ref reader, options)) {
            // The supplied delegate has fully handled the extension data.
            reader.Read();
            continue;
          }
        }
        extensions ??= [ ];
        if (reader.TokenType == JsonTokenType.StartObject) {
          // LB-1836: this is a violation of the JSPF spec, but it's what ListenBrainz currently does.
          extensions.Add(id, [reader.GetOptionalObject(options)]);
        }
        else {
          extensions.Add(id, reader.ReadList(AnyObjectReader.Instance, options));
        }
      }
      catch (Exception e) {
        throw new FailedProperty(prop, e);
      }
      reader.Read();
    }
    return reader.TokenType == JsonTokenType.EndObject ? extensions : throw new MissingEndOfObject("extension");
  }

}
