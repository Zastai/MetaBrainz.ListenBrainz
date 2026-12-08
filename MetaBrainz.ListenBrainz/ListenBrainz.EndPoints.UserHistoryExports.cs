using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using MetaBrainz.Common;
using MetaBrainz.ListenBrainz.Interfaces;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz;

public sealed partial class ListenBrainz {

  #region /1/export/{id}

  /// <summary>Gets information about a specific user history export.</summary>
  /// <param name="id">The ID of the user history export to retrieve.</param>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>The requested user history export.</returns>
  /// <remarks>This requires <see cref="UserToken"/> to be set.</remarks>
  /// <exception cref="HttpError">
  /// When the web service sends a response indicating an error. Error code 404 is returned when the specified ID either does not
  /// exist, or belongs to a user other than the one whose token is set in <see cref="UserToken"/>.
  /// </exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<IExportInfo> GetUserHistoryExportAsync(int id, CancellationToken cancellationToken = default)
    => this.GetAsync<IExportInfo, ExportInfo>($"export/{id}", null, cancellationToken);

  #endregion

  #region /1/export/{id}/delete

  /// <summary>Deletes a specific user history export.</summary>
  /// <param name="id">The ID of the user history export to delete.</param>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <return>A task that will perform the operation.</return>
  /// <remarks>This requires <see cref="UserToken"/> to be set.</remarks>
  /// <exception cref="HttpError">
  /// When the web service sends a response indicating an error. Error code 404 is returned when the specified ID either does not
  /// exist, or belongs to a user other than the one whose token is set in <see cref="UserToken"/>.
  /// </exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task DeleteUserHistoryExportAsync(int id, CancellationToken cancellationToken = default) {
    // This returns '{ "success": true }' - should that be validated? Or should this be changed to return a bool?
    return this.PostAsync($"export/{id}/delete", "", null, cancellationToken);
  }

  #endregion

  #region /1/export/list

  /// <summary>Lists the user history exports for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>
  /// The user history exports for the authenticated user; this will be an empty array when no exports were requested (or they have
  /// all expired).
  /// </returns>
  /// <remarks>This requires <see cref="UserToken"/> to be set.</remarks>
  /// <exception cref="HttpError">When the web service sends a response indicating an error.</exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<IExportInfo[]> ListUserHistoryExportsAsync(CancellationToken cancellationToken = default)
    => this.GetAsync<IExportInfo[], ExportInfo[]>("export/list", null, cancellationToken);

  #endregion

}
