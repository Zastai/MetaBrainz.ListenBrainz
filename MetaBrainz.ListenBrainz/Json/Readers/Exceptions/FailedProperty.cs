using System;
using System.Text.Json;

namespace MetaBrainz.ListenBrainz.Json.Readers.Exceptions;

internal sealed class FailedProperty(string property, Exception? cause)
  : JsonException($"Failed to deserialize the '{property}' property.", cause);
