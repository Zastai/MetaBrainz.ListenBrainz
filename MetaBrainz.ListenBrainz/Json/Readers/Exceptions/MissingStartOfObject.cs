using System.Text.Json;

namespace MetaBrainz.ListenBrainz.Json.Readers.Exceptions;

internal sealed class MissingStartOfObject(string property)
  : JsonException($"Start of object not found for the '{property}' property.");
