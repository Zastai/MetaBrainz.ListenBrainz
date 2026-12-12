using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using MetaBrainz.Common;
using MetaBrainz.Common.Json;
using MetaBrainz.ListenBrainz.Json;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz;

public sealed partial class ListenBrainz {

  #region JSON Options

  private static readonly JsonSerializerOptions JsonReaderOptions = JsonUtils.CreateReaderOptions(Converters.Readers);

  private static readonly JsonSerializerOptions JsonWriterOptions = JsonUtils.CreateWriterOptions(Converters.Writers);

  #endregion

  #region Basic Request Execution

  private Uri BuildUri(string path, string? extra = null)
    => new UriBuilder(this.UrlScheme, this.Server, this.Port, ListenBrainz.WebServiceRoot + path, extra).Uri;

  private async Task<Stream> DownloadAsync(string endPoint, CancellationToken ct = default) {
    // Note: no 'using' in this case.
    var response = await this.PerformDownloadAsync(endPoint, ct).ConfigureAwait(false);
    if (response.StatusCode is not HttpStatusCode.NoContent) {
      // We cannot dispose the response here, because that would invalidate the stream.
      return await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
    }
    response.Dispose();
    return Stream.Null;
  }

  private async Task DownloadAsync(
    string endPoint, string folder, string? file = null, bool overwrite = false, CancellationToken ct = default
  ) {
    using var response = await this.PerformDownloadAsync(endPoint, ct).ConfigureAwait(false);
    file ??= response.Content.Headers.ContentDisposition?.FileName;
    if (file is null) {
      throw new ArgumentNullException(nameof(file), "No file name provided, and the request did not provide a default name.");
    }
    if (file.ContainsAny(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar, Path.VolumeSeparatorChar)) {
      var msg = $"The file name for a download ({file}) should be a simple file name without directory/drive components.";
      throw new ArgumentException(msg, nameof(file));
    }
    var path = Path.Combine(folder, file);
    await using var fs = new FileStream(path, overwrite ? FileMode.Create : FileMode.CreateNew, FileAccess.Write);
    if (response.StatusCode is not HttpStatusCode.NoContent) {
      await using var rs = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
      await rs.CopyToAsync(fs, ct);
    }
  }

  private async Task<TInterface> GetAsync<TInterface, TObject>(
    string endPoint, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) where TInterface : class where TObject : class, TInterface {
    using var response = await this.PerformGetAsync(endPoint, options, ct).ConfigureAwait(false);
    var jsonTask = JsonUtils.GetJsonContentAsync<TObject>(response, ListenBrainz.JsonReaderOptions, ct);
    return await jsonTask.ConfigureAwait(false);
  }

  private async Task<TInterface?> GetOptionalAsync<TInterface, TObject>(
    string endPoint, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) where TInterface : class where TObject : class, TInterface {
    using var response = await this.PerformGetAsync(endPoint, options, ct).ConfigureAwait(false);
    if (response.StatusCode == HttpStatusCode.NoContent) {
      return null;
    }
    var task = JsonUtils.GetJsonContentAsync<TObject>(response, ListenBrainz.JsonReaderOptions, ct);
    return await task.ConfigureAwait(false);
  }

  private static Dictionary<string, string> OptionsForPageableResource(int capacity, int? count, int? offset) {
    var options = new Dictionary<string, string>(capacity);
    if (count is not null) {
      options.Add("count", count.Value.ToString(CultureInfo.InvariantCulture));
    }
    if (offset is not null) {
      options.Add("offset", offset.Value.ToString(CultureInfo.InvariantCulture));
    }
    return options;
  }

  private Task<HttpResponseMessage> PerformDownloadAsync(string endPoint, CancellationToken ct)
    => this.PerformRequestAsync(endPoint, HttpMethod.Get, null, null, HttpCompletionOption.ResponseHeadersRead, ct);

  private Task<HttpResponseMessage> PerformGetAsync(string endPoint, IDictionary<string, string>? options, CancellationToken ct)
    => this.PerformRequestAsync(endPoint, HttpMethod.Get, null, options, HttpCompletionOption.ResponseContentRead, ct);

  private Task<HttpResponseMessage> PerformPostAsync(
    string endPoint, string? body, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) {
    var content = body is null ? null : new StringContent(body, Encoding.UTF8, "application/json");
    return this.PerformRequestAsync(endPoint, HttpMethod.Post, content, options, HttpCompletionOption.ResponseContentRead, ct);
  }

  private async Task<HttpResponseMessage> PerformRequestAsync(
    string endPoint, HttpMethod method, HttpContent? content, IDictionary<string, string>? options, HttpCompletionOption co,
    CancellationToken ct
  ) {
    var request = new HttpRequestMessage(method, this.BuildUri(endPoint, ListenBrainz.QueryString(options)));
    var ts = ListenBrainz.TraceSource;
    ts.TraceEvent(TraceEventType.Verbose, 1, "WEB SERVICE REQUEST: {0} {1}", method.Method, request.RequestUri);
    var client = this.Client;
    {
      var headers = request.Headers;
      headers.Accept.Add(ListenBrainz.AcceptHeader);
      headers.Authorization = this._authorization;
      // Use whatever user agent the client has set, plus our own.
      {
        var userAgent = headers.UserAgent;
        foreach (var ua in client.DefaultRequestHeaders.UserAgent) {
          userAgent.Add(ua);
        }
        userAgent.Add(ListenBrainz.LibraryProductInfo);
        userAgent.Add(ListenBrainz.LibraryComment);
      }
    }
    request.Content = content;
    if (ts.Switch.ShouldTrace(TraceEventType.Verbose)) {
      ts.TraceEvent(TraceEventType.Verbose, 2, "HEADERS: {0}", TextUtils.FormatMultiLine(request.Headers.ToString()));
      if (request.Content is not null) {
        var headers = request.Content.Headers;
        ts.TraceEvent(TraceEventType.Verbose, 3, "BODY ({0}, {1} bytes): {2}", headers.ContentType, headers.ContentLength ?? 0,
                      TextUtils.FormatMultiLine(await request.Content.ReadAsStringAsync(ct)));
      }
      else {
        ts.TraceEvent(TraceEventType.Verbose, 3, "NO BODY");
      }
    }
    var response = await client.SendAsync(request, co, ct).ConfigureAwait(false);
    if (ts.Switch.ShouldTrace(TraceEventType.Verbose)) {
      ts.TraceEvent(TraceEventType.Verbose, 4, "WEB SERVICE RESPONSE: {0:D}/{0} '{1}' (v{2})", response.StatusCode,
                    response.ReasonPhrase, response.Version);
      ts.TraceEvent(TraceEventType.Verbose, 5, "HEADERS: {0}", TextUtils.FormatMultiLine(response.Headers.ToString()));
      ts.TraceEvent(TraceEventType.Verbose, 6, "CONTENT HEADERS: {0}",
                    TextUtils.FormatMultiLine(response.Content.Headers.ToString()));
    }
    var rateLimitInfo = new RateLimitInfo(response.Headers);
    this.RateLimitInfo = rateLimitInfo;
    try {
      return await response.EnsureSuccessfulAsync(ct).ConfigureAwait(false);
    }
    catch (HttpError error) {
      // If we get an error with content that can be interpreted as an ErrorInfo structure, wrap it in an error containing that info
      if (!string.IsNullOrEmpty(error.Content)) {
        ErrorInfo? ei;
        try {
          ei = JsonSerializer.Deserialize<ErrorInfo>(error.Content, ListenBrainz.JsonReaderOptions);
          if (ei is null) {
            throw new JsonException("Error info was null.");
          }
        }
        catch (Exception e) {
          ts.TraceEvent(TraceEventType.Verbose, 7, "FAILED TO PARSE ERROR RESPONSE CONTENT AS JSON: {0}", e.Message);
          ei = null;
        }
        if (ei is not null) {
          var reason = error.Reason;
          if (ei.Code != (int) response.StatusCode) {
            ts.TraceEvent(TraceEventType.Verbose, 8, "ERROR CODE ({0}) DOES NOT MATCH HTTP STATUS CODE", ei.Code);
            reason = "Error";
          }
          if (ei.UnhandledProperties is not null) {
            foreach (var prop in ei.UnhandledProperties) {
              ts.TraceEvent(TraceEventType.Verbose, 9, "UNEXPECTED ERROR PROPERTY: {0} -> {1}", prop.Key, prop.Value);
            }
          }
          throw new HttpError((HttpStatusCode) ei.Code, reason, response.Version, ei.Error, error);
        }
      }
      throw;
    }
  }

  private Task PostAsync<T>(
    string endPoint, T content, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) {
    var body = JsonSerializer.Serialize(content, ListenBrainz.JsonWriterOptions);
    return this.PostAsync(endPoint, body, options, ct);
  }

  private Task<TInterface> PostAsync<TInterface, TObject, TContent>(
    string endPoint, TContent content, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) where TInterface : class where TObject : class, TInterface {
    var body = JsonSerializer.Serialize(content, ListenBrainz.JsonWriterOptions);
    return this.PostAsync<TInterface, TObject>(endPoint, body, options, ct);
  }

  private async Task PostAsync(
    string endPoint, string? body, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) {
    using var response = await this.PerformPostAsync(endPoint, body, options, ct).ConfigureAwait(false);
    if (ListenBrainz.TraceSource.Switch.ShouldTrace(TraceEventType.Verbose)) {
      var message = await response.GetStringContentAsync(ct).ConfigureAwait(false);
      if (message.Length > 0) {
        ListenBrainz.TraceSource.TraceEvent(TraceEventType.Verbose, 10, "MESSAGE: {0}", TextUtils.FormatMultiLine(message));
      }
    }
  }

  private async Task<TInterface> PostAsync<TInterface, TObject>(
    string endPoint, string? body, IDictionary<string, string>? options = null, CancellationToken ct = default
  ) where TInterface : class where TObject : class, TInterface {
    using var response = await this.PerformPostAsync(endPoint, body, options, ct).ConfigureAwait(false);
    var task = JsonUtils.GetJsonContentAsync<TObject>(response, ListenBrainz.JsonReaderOptions, ct);
    return await task.ConfigureAwait(false);
  }

  #endregion

  #region Utility Methods

  private static string QueryString(IDictionary<string, string>? options) {
    if (options is null || options.Count == 0) {
      return "";
    }
    var sb = new StringBuilder();
    var separator = '?';
    foreach (var option in options) {
      // Assumption: the keys will always be simple snake or kebab case and therefore never need escaping.
      sb.Append(separator).Append(option.Key).Append('=').Append(Uri.EscapeDataString(option.Value));
      separator = '&';
    }
    return sb.ToString();
  }

  #endregion

}
