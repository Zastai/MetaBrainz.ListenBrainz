using System.Text.Json;

namespace MetaBrainz.ListenBrainz.Json.Readers.Exceptions;

internal sealed class MissingProperty(string property) : JsonException($"Expected '{property}' property not found or null.");
