using System;

using JetBrains.Annotations;

using MetaBrainz.Common.Json;
using MetaBrainz.ListenBrainz.Interfaces;

namespace MetaBrainz.ListenBrainz.Objects;

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
internal sealed class RelatedResource : JsonBasedObject, IRelatedResource {

  public required Uri Location { get; init; }

  public required string Type { get; init; }

}
