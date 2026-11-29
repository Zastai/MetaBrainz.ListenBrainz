using System.Collections.Generic;

using JetBrains.Annotations;

namespace MetaBrainz.ListenBrainz.Interfaces;

/// <summary>Artist-oriented listening statistics.</summary>
[PublicAPI]
public interface IArtistActivity : IStatistics {

  /// <summary>Listening statistics for a number of artists.</summary>
  IReadOnlyList<IArtistActivityInfo> Artists { get; }

}
