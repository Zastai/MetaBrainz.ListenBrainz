using System.Diagnostics.CodeAnalysis;

using MetaBrainz.Common.Json;

namespace MetaBrainz.ListenBrainz;

/// <summary>The status of a requested export.</summary>
public enum ExportStatus {

  /// <summary>The export has completed and the resulting data file is available on the server.</summary>
  Completed,

  /// <summary>The export has started on the server.</summary>
  Running,

  /// <summary>The export has been requested, but the server has not started it yet.</summary>
  Waiting,

  /// <summary>
  /// An unknown export status was returned; check the object's <see cref="IJsonBasedObject.UnhandledProperties"/> for the specific
  /// value found.
  /// </summary>
  Unknown,

}

internal static class ExportStatusExtensions {

  extension(ExportStatus status) {

    [return: NotNullIfNotNull(nameof(text))]
    public static ExportStatus? ParseText(string? text) {
      if (text is null) {
        return null;
      }
      return text switch {
        "completed" => ExportStatus.Completed,
        "in_progress" => ExportStatus.Running,
        "waiting" => ExportStatus.Waiting,
        _ => ExportStatus.Unknown,
      };
    }

  }

}
