using System;
using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

using MetaBrainz.Common.Json;

namespace MetaBrainz.ListenBrainz;

/// <summary>The range covered by a set of statistics.</summary>
[PublicAPI]
public enum StatisticsRange {

  /// <summary>The statistics cover all available data.</summary>
  AllTime,

  /// <summary>The statistics cover half a year of data.</summary>
  HalfYearly,

  /// <summary>The statistics cover a whole month of data.</summary>
  Month,

  /// <summary>The statistics cover a quarter of data.</summary>
  Quarter,

  /// <summary>The statistics cover the current month's data.</summary>
  ThisMonth,

  /// <summary>The statistics cover the current week's data.</summary>
  ThisWeek,

  /// <summary>The statistics cover the current year's data.</summary>
  ThisYear,

  /// <summary>The statistics cover a week of data.</summary>
  Week,

  /// <summary>The statistics cover a year of data.</summary>
  Year,

  /// <summary>
  /// The range was specified as an unknown value; check the object's <see cref="IJsonBasedObject.UnhandledProperties"/> for the
  /// specific value used.
  /// </summary>
  Unknown,

}

internal static class StatisticsRangeExtensions {

  extension(StatisticsRange range) {

    [return: NotNullIfNotNull(nameof(text))]
    public static StatisticsRange? ParseText(string? text) {
      if (text is null) {
        return null;
      }
      return text switch {
        "all_time" => StatisticsRange.AllTime,
        "half_yearly" => StatisticsRange.HalfYearly,
        "month" => StatisticsRange.Month,
        "quarter" => StatisticsRange.Quarter,
        "this_month" => StatisticsRange.ThisMonth,
        "this_week" => StatisticsRange.ThisWeek,
        "this_year" => StatisticsRange.ThisYear,
        "week" => StatisticsRange.Week,
        "year" => StatisticsRange.Year,
        _ => StatisticsRange.Unknown,
      };
    }

    public string ToJson() => range switch {
      StatisticsRange.AllTime => "all_time",
      StatisticsRange.HalfYearly => "half_yearly",
      StatisticsRange.Month => "month",
      StatisticsRange.Quarter => "quarter",
      StatisticsRange.ThisMonth => "this_month",
      StatisticsRange.ThisWeek => "this_week",
      StatisticsRange.ThisYear => "this_year",
      StatisticsRange.Week => "week",
      StatisticsRange.Year => "year",
      _ => throw new ArgumentOutOfRangeException(nameof(range), range, "Invalid statistics range specified.")
    };

  }

}
