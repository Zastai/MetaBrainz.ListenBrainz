using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using MetaBrainz.Common;
using MetaBrainz.ListenBrainz.Interfaces;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz;

public sealed partial class ListenBrainz {

  #region /1/export

  /// <summary>Requests a complete history export for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>Information about the requested user history export.</returns>
  /// <exception cref="HttpError">When the web service sends a response indicating an error.</exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<IExportInfo> RequestUserHistoryExportAsync(CancellationToken cancellationToken = default)
    => this.PostAsync<IExportInfo, ExportInfo>("export", null, null, cancellationToken);

  /// <summary>Requests a partial history export for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <param name="rangeStart">
  /// The start of the date range to export (with a precision of seconds), or <see langword="null"/> to start from the user's very
  /// first listen.
  /// </param>
  /// <param name="rangeEnd">
  /// The end of the date range to export (with a precision of seconds), or <see langword="null"/> to end at the user's most recent
  /// listen.
  /// </param>
  /// <returns>Information about the requested user history export.</returns>
  /// <exception cref="HttpError">When the web service sends a response indicating an error.</exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<IExportInfo> RequestUserHistoryExportAsync(DateTimeOffset? rangeStart, DateTimeOffset? rangeEnd,
                                                         CancellationToken cancellationToken = default)
    => this.RequestUserHistoryExportAsync(rangeStart?.ToUnixTimeSeconds(), rangeEnd?.ToUnixTimeSeconds(), cancellationToken);

  /// <summary>Requests a partial history export for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <param name="rangeStart">
  /// The start of the date range to export (expressed as the number of seconds since
  /// <see cref="DateTimeOffset.UnixEpoch">the Unix time epoch</see>), or <see langword="null"/> to start from the user's very first
  /// listen.
  /// </param>
  /// <param name="rangeEnd">
  /// The end of the date range to export (expressed as the number of seconds since
  /// <see cref="DateTimeOffset.UnixEpoch">the Unix time epoch</see>), or <see langword="null"/> to end at the user's most recent
  /// listen.
  /// </param>
  /// <returns>Information about the requested user history export.</returns>
  /// <exception cref="HttpError">When the web service sends a response indicating an error.</exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<IExportInfo> RequestUserHistoryExportAsync(long? rangeStart, long? rangeEnd,
                                                         CancellationToken cancellationToken = default) {
    var request = new ExportRequest {
      RangeStart = rangeStart,
      RangeEnd = rangeEnd,
    };
    return this.PostAsync<IExportInfo, ExportInfo, ExportRequest>("export", request, null, cancellationToken);
  }

  #endregion

  #region /1/export/{id}

  /// <summary>
  /// Gets information about a specific history export for the user whose token is set in <see cref="UserToken"/>.
  /// </summary>
  /// <param name="id">The ID of the user history export to retrieve.</param>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>The requested user history export.</returns>
  /// <exception cref="HttpError">
  /// When the web service sends a response indicating an error. Error code 404 is returned when the specified ID either does not
  /// exist, or belongs to a user other than the one whose token is set in <see cref="UserToken"/>.
  /// </exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<IExportInfo> GetUserHistoryExportAsync(int id, CancellationToken cancellationToken = default)
    => this.GetAsync<IExportInfo, ExportInfo>($"export/{id}", null, cancellationToken);

  #endregion

  #region /1/export/{id}/delete

  /// <summary>Deletes a specific history export for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="id">The ID of the user history export to delete.</param>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <return><see langword="true"/> when the deletion succeeded; <see langword="false"/> otherwise.</return>
  /// <remarks>
  /// Currently, all errors are reported as HTTP errors, which are mapped to exceptions; so, in practice, this will always return
  /// <see langword="true"/>.
  /// </remarks>
  /// <exception cref="HttpError">
  /// When the web service sends a response indicating an error. Error code 404 is returned when the specified ID either does not
  /// exist, or belongs to a user other than the one whose token is set in <see cref="UserToken"/>.
  /// </exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public async Task<bool> DeleteUserHistoryExportAsync(int id, CancellationToken cancellationToken = default) {
    // This is documented as always returning '{ "success": true }'; return the success value, in case that ever changes.
    var result = await this.PostAsync<SimpleResult, SimpleResult>($"export/{id}/delete", "", null, cancellationToken);
    return result.Success;
  }

  #endregion

  #region /1/export/{id}/download

  /// <summary>Downloads a specific history export for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="id">The ID of the user history export to download.</param>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>A stream with the export data file's contents.</returns>
  /// <exception cref="HttpError">
  /// When the web service sends a response indicating an error. Error code 404 is returned when the specified ID does not exist,
  /// belongs to a user other than the one whose token is set in <see cref="UserToken"/>, has not yet completed processing, or has
  /// had its data file deleted from the server.
  /// </exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  public Task<Stream> DownloadUserHistoryExportAsync(int id, CancellationToken cancellationToken = default)
    => this.DownloadAsync($"export/{id}/download", cancellationToken);

  /// <summary>Downloads a specific history export for the user whose token is set in <see cref="UserToken"/>.</summary>
  /// <param name="id">The ID of the user history export to download.</param>
  /// <param name="folder">The folder where the export's data file should be stored.</param>
  /// <param name="file">
  /// The file name to use for the export's data file; this must not include any path component. If this is <see langword="null"/>
  /// or not specified, the file name provided by the server (also reported in <see cref="IExportInfo.FileName"/>) will be used.
  /// </param>
  /// <param name="overwrite">Indicates whether the output file should be overwritten if it exists already.</param>
  /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
  /// <returns>A stream with the export data zip file's contents.</returns>
  /// <exception cref="ArgumentException">When <paramref name="file"/> is not a simple file name.</exception>
  /// <exception cref="ArgumentNullException">
  /// When <paramref name="file"/> was <see langword="null"/> or not specified, and the server did not provide a file name either.
  /// </exception>
  /// <exception cref="HttpError">
  /// When the web service sends a response indicating an error. Error code 404 is returned when the specified ID does not exist,
  /// belongs to a user other than the one whose token is set in <see cref="UserToken"/>, has not yet completed processing, or has
  /// had its data file deleted from the server.
  /// </exception>
  /// <exception cref="HttpRequestException">When there was a problem sending the web service request.</exception>
  /// <exception cref="IOException">
  /// When there was a problem writing the data file to disk. This includes cases where the file already exists and
  /// <paramref name="overwrite"/> was not specified as <see langword="true"/>.
  /// </exception>
  public Task DownloadUserHistoryExportAsync(int id, string folder, string? file = null, bool overwrite = false,
                                             CancellationToken cancellationToken = default)
    => this.DownloadAsync($"export/{id}/download", folder, file, overwrite, cancellationToken);

  #endregion

  #region /1/export/list

  /// <summary>Lists the history exports for the user whose token is set in <see cref="UserToken"/>.</summary>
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
