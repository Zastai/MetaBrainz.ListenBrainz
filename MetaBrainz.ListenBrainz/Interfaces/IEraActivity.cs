using System.Collections.Generic;

using JetBrains.Annotations;

namespace MetaBrainz.ListenBrainz.Interfaces;

/// <summary>Listening information by release year.</summary>
[PublicAPI]
public interface IEraActivity : IStatistics {

  /// <summary>Listening information grouped by release year.</summary>
  IReadOnlyList<IYearlyActivity>? Activity { get; }

}
