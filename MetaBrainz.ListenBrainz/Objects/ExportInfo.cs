using System;

using MetaBrainz.Common.Json;
using MetaBrainz.ListenBrainz.Interfaces;

namespace MetaBrainz.ListenBrainz.Objects;

internal sealed class ExportInfo : JsonBasedObject, IExportInfo {

  public DateTimeOffset? AvailableUntil { get; init; }

  public DateTimeOffset? Created { get; init; }

  public string? FileName { get; init; }

  public long? FileSize { get; init; }

  public required int Id { get; init; }

  public required string Progress { get; init; }

  public DateTimeOffset? RangeEnd { get; init; }

  public DateTimeOffset? RangeStart { get; init; }

  public required ExportStatus Status { get; init; }

  public required ExportType Type { get; init; }

}
