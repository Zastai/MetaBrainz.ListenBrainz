using System;
using System.Collections.Generic;
using System.Text.Json;

using MetaBrainz.Common.Json;
using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Json.Readers.Exceptions;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Readers;

internal sealed class ExportInfoReader : ObjectReader<ExportInfo> {

  public static readonly ExportInfoReader Instance = new();

  protected override ExportInfo ReadObjectContents(ref Utf8JsonReader reader, JsonSerializerOptions options) {
    DateTimeOffset? availableUntil = null;
    DateTimeOffset? created = null;
    string? fileName = null;
    long? fileSize = null;
    int? id = null;
    string? progress = null;
    DateTimeOffset? rangeEnd = null;
    DateTimeOffset? rangeStart = null;
    ExportStatus? status = null;
    ExportType? type = null;
    Dictionary<string, object?>? rest = null;
    while (reader.TokenType == JsonTokenType.PropertyName) {
      var prop = reader.GetPropertyName();
      try {
        reader.Read();
        switch (prop) {
          case "available_until":
            availableUntil = reader.GetOptionalDateTimeOffset();
            break;
          case "created":
            created = reader.GetOptionalDateTimeOffset();
            break;
          case "end_time": {
            var unixTime = reader.GetOptionalInt64();
            rangeEnd = unixTime is null ? null : DateTimeOffset.FromUnixTimeSeconds(unixTime.Value);
            break;
          }
          case "export_id":
            id = reader.GetInt32();
            break;
          case "filename":
            fileName = reader.GetString();
            break;
          case "filesize":
            fileSize = reader.GetInt64();
            break;
          case "progress":
            progress = reader.GetString();
            break;
          case "start_time": {
            var unixTime = reader.GetOptionalInt64();
            rangeStart = unixTime is null ? null : DateTimeOffset.FromUnixTimeSeconds(unixTime.Value);
            break;
          }
          case "status":
            status = ExportStatus.ParseText(reader.GetString());
            if (status == ExportStatus.Unknown) {
              goto default; // also register it as an unhandled property
            }
            break;
          case "type":
            type = ExportType.ParseText(reader.GetString());
            if (type == ExportType.Unknown) {
              goto default; // also register it as an unhandled property
            }
            break;
          default:
            rest ??= [];
            rest[prop] = reader.GetOptionalObject(options);
            break;
        }
      }
      catch (Exception e) {
        throw new FailedProperty(prop, e);
      }
      reader.Read();
    }
    return new ExportInfo {
      AvailableUntil = availableUntil,
      Created = created,
      FileName = fileName,
      FileSize = fileSize,
      Id = id ?? throw new MissingProperty("export_id"),
      Progress = progress ?? throw new MissingProperty("progress"),
      RangeEnd = rangeEnd,
      RangeStart = rangeStart,
      Status = status ?? throw new MissingProperty("status"),
      Type = type ?? throw new MissingProperty("type"),
      UnhandledProperties = rest,
    };
  }

}
