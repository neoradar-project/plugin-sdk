using System;

namespace NeoRadar.PluginSdk.Weather;

/// <summary>
/// Represents a METAR the client holds.
/// </summary>
public sealed record Metar
{
    /// <summary>
    /// Gets the airport's ICAO code.
    /// </summary>
    public string Icao { get; init; } = string.Empty;

    /// <summary>
    /// Gets the METAR text as received.
    /// </summary>
    public string RawText { get; init; } = string.Empty;

    /// <summary>
    /// Gets when the client received the METAR.
    /// </summary>
    public DateTimeOffset RetrievedAtUtc { get; init; }
}

/// <summary>
/// Represents the QNH that applies at a point.
/// </summary>
public sealed record QnhReading
{
    /// <summary>
    /// Gets the QNH in hectopascals.
    /// </summary>
    public double QnhHpa { get; init; }

    /// <summary>
    /// Gets the ICAO code of the airport whose METAR gives the QNH.
    /// </summary>
    public string SourceIcao { get; init; } = string.Empty;

    /// <summary>
    /// Gets the distance from the point to that airport in nautical miles.
    /// </summary>
    public double DistanceNm { get; init; }
}
