using System.Threading;
using System.Threading.Tasks;

using MetaBrainz.ListenBrainz.Interfaces;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz;

public sealed partial class ListenBrainz {

  #region /1/export/list

  /// <summary>Lists a user's user history exports.</summary>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>
  /// The user history exports for the authenticated user; this will be an empty array when no exports were requested (or they all
  /// expired).
  /// </returns>
  /// <remarks>This requires <see cref="UserToken"/> to be set.</remarks>
  public Task<IExportInfo[]> ListUserHistoryExportsAsync(CancellationToken cancellationToken = default)
    => this.GetAsync<IExportInfo[], ExportInfo[]>("export/list", null, cancellationToken);

  #endregion

}
