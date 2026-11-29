using System.Collections.Generic;

using JetBrains.Annotations;

namespace MetaBrainz.ListenBrainz.Interfaces;

/// <summary>Listening information for artists over time.</summary>
[PublicAPI]
public interface IArtistEvolutionActivity : IStatistics {

  /// <summary>Artist listening information over a given period of time.</summary>
  IReadOnlyList<IArtistTimeRange> Activity { get; }

}
