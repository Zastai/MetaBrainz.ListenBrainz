using System;
using System.Collections.Generic;

using MetaBrainz.Common.Json;
using MetaBrainz.ListenBrainz.Interfaces.JSPF;

namespace MetaBrainz.ListenBrainz.Interfaces;

/// <summary>"Year in Music" data.</summary>
/// <remarks>This data is not currently documented, so the field documentation is provisional.</remarks>
public interface IYearInMusicData : IJsonBasedObject {

  /// <summary>The total number of (distinct) artists listened to over the course of the year.</summary>
  int? ArtistCount { get; }

  /// <summary>Artist listening information over the course of the year.</summary>
  IReadOnlyList<IArtistTimeRange>? ArtistEvolutionActivity { get; }

  /// <summary>Information about artist listen counts, grouped by country.</summary>
  IReadOnlyList<IArtistCountryInfo>? ArtistMap { get; }

  /// <summary>The weekday that sees the most listens recorded.</summary>
  string? DayOfWeek { get; }

  /// <summary>Listening information grouped by genre and hour of day.</summary>
  IReadOnlyList<IGenreActivityDetails>? GenreActivity { get; }

  /// <summary>The total number of listens that were recorded over the course of the year.</summary>
  int? ListenCount { get; }

  /// <summary>The total amount of recorded listening time over the course of the year.</summary>
  TimeSpan? ListeningTime { get; }

  /// <summary>The number of listens recorded on each day of the year.</summary>
  IReadOnlyList<IListenTimeRange>? ListensPerDay { get; }

  /// <summary>
  /// Information about the number of listens for recordings released in a particular year.<br/>
  /// The key is the release year, the value is the listen count.
  /// </summary>
  IReadOnlyDictionary<string, int>? MostListenedYear { get; }

  /// <summary>The total number of (distinct) new artists listened to over the course of the year.</summary>
  int? NewArtistsDiscovered { get; }

  /// <summary>Information about new releases from the user's top artists.</summary>
  IReadOnlyList<INewRelease>? NewReleasesOfTopArtists { get; }

  /// <summary>The total number of (distinct) recordings (tracks) listened to over the course of the year.</summary>
  int? RecordingCount { get; }

  /// <summary>The total number of (distinct) release groups (albums) listened to over the course of the year.</summary>
  int? ReleaseGroupCount { get; }

  /// <summary>Users with tastes similar to this one.</summary>
  IReadOnlySet<ISimilarUser>? SimilarUsers { get; }

  /// <summary>Information about a user's top artists.</summary>
  IReadOnlyList<ITopArtist>? TopArtists { get; }

  /// <summary>Playlist for the "top discoveries for this year".</summary>
  IPlaylist? TopDiscoveriesPlaylist { get; }

  /// <summary>Information about a user's top genres.</summary>
  IReadOnlyList<ITopGenre>? TopGenres { get; }

  /// <summary>Playlist for the "top missed recordings for this year".</summary>
  IPlaylist? TopMissedRecordingsPlaylist { get; }

  /// <summary>Information about a user's top recordings (tracks).</summary>
  IReadOnlyList<ITopRecording>? TopRecordings { get; }

  /// <summary>Information about a user's top release groups (albums).</summary>
  IReadOnlyList<IReleaseGroupInfo>? TopReleaseGroups { get; }

}
