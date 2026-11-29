using System;

using JetBrains.Annotations;

namespace MetaBrainz.ListenBrainz.Interfaces;

/// <summary>A resource that is related to a track or listen.</summary>
[PublicAPI]
public interface IRelatedResource {

  /// <summary>The location of the resource.</summary>
  Uri Location { get; }

  /// <summary>The type of relation for the resource.</summary>
  string Type { get; }

}
