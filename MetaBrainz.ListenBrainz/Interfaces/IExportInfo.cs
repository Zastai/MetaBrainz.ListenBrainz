using System;

using JetBrains.Annotations;

namespace MetaBrainz.ListenBrainz.Interfaces;

/// <summary>Information about a requested export.</summary>
[PublicAPI]
public interface IExportInfo {

  /// <summary>The expiration date for the exported data.</summary>
  /// <remarks>This is only set on completed exports.</remarks>
  DateTimeOffset? AvailableUntil { get; }

  /// <summary>The time at which the export was requested.</summary>
  DateTimeOffset? Created { get; }

  /// <summary>The name of the export's data file on the server.</summary>
  /// <remarks>This is only set once the export has started processing.</remarks>
  string? FileName { get; }

  /// <summary>The size of the export's data file on the server, in bytes.</summary>
  /// <remarks>This is only set on completed exports.</remarks>
  long? FileSize { get; }

  /// <summary>The export identifier, for use in other requests.</summary>
  int Id { get; }

  /// <summary>A textual description of the status of the export.</summary>
  /// <remarks>This will include detailed progress when <see cref="Status"/> is <see cref="ExportStatus.Running"/>.</remarks>
  string Progress { get; }

  /// <summary>The ending timestamp for the export, if one was set.</summary>
  DateTimeOffset? RangeEnd { get; }

  /// <summary>The starting timestamp for the export, if one was set.</summary>
  DateTimeOffset? RangeStart { get; }

  /// <summary>The status of the export.</summary>
  ExportStatus Status { get; }

  /// <summary>The type of content in the export.</summary>
  ExportType Type { get; }

}
