using System.Text.Json;

using MetaBrainz.Common.Json.Converters;
using MetaBrainz.ListenBrainz.Objects;

namespace MetaBrainz.ListenBrainz.Json.Writers;

internal sealed class ExportRequestWriter : ObjectWriter<ExportRequest> {

  public static readonly ExportRequestWriter Instance = new();

  protected override void WriteObjectContents(Utf8JsonWriter writer, ExportRequest value, JsonSerializerOptions options) {
    if (value.RangeStart is not null) {
      writer.WriteNumber("start_time", value.RangeStart.Value);
    }
    if (value.RangeEnd is not null) {
      writer.WriteNumber("end_time", value.RangeEnd.Value);
    }
  }

}
