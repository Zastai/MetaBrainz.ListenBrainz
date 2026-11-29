using System.Text.Json;

namespace MetaBrainz.ListenBrainz.Json.Readers.Exceptions;

internal sealed class MissingEndOfObject(string property)
  : JsonException($"End of object not found for the '{property}' property.");
