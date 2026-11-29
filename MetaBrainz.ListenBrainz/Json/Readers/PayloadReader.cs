using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal abstract class PayloadReader<T> : ObjectReader<T> {

  protected sealed override T ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    if (reader.TokenType != JsonTokenType.PropertyName || reader.GetPropertyName() is not "payload") {
      throw new MissingProperty("payload");
    }
    reader.Read();
    if (reader.TokenType != JsonTokenType.StartObject) {
      throw new MissingStartOfObject("payload");
    }
    reader.Read();
    var payload = this.ReadPayload(ref reader, options);
    if (reader.TokenType != JsonTokenType.EndObject) {
      throw new MissingEndOfObject("payload");
    }
    reader.Read();
    return payload;
  }

  protected abstract T ReadPayload(ref Utf8JsonReader reader, JsonSerializerOptions options);

}
