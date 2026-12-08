using System.Diagnostics.CodeAnalysis;

using MetaBrainz.Common.Json;

namespace MetaBrainz.ListenBrainz;

/// <summary>The content type for a data export.</summary>
public enum ExportType {

  /// <summary>A user's listening history.</summary>
  UserHistory,

  /// <summary>
  /// An unknown export type was returned; check the object's <see cref="IJsonBasedObject.UnhandledProperties"/> for the specific
  /// value found.
  /// </summary>
  Unknown,

}

internal static class ExportTypeExtensions {

  extension(ExportType status) {

    [return: NotNullIfNotNull(nameof(text))]
    public static ExportType? ParseText(string? text) {
      if (text is null) {
        return null;
      }
      return text switch {
        "export_all_user_data" => ExportType.UserHistory,
        _ => ExportType.Unknown,
      };
    }

  }

}
