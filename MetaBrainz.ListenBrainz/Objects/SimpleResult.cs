using MetaBrainz.Common.Json;

namespace MetaBrainz.ListenBrainz.Objects;

internal sealed class SimpleResult : JsonBasedObject {

  public bool Success { get; init; }

}
