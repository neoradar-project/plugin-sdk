using System;

namespace NeoRadar.PluginSdk.Sector;

/// <summary>
/// Represents one sector a flight is predicted to cross.
/// </summary>
public sealed record PredictedSector
{
    /// <summary>
    /// Gets the sector's id.
    /// </summary>
    public string SectorId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsign of the controller working the sector, or empty when nobody works it.
    /// </summary>
    public string OwnerCallsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets the predicted time of entry, or null when the prediction gives none.
    /// </summary>
    public DateTimeOffset? EntryUtc { get; init; }

    /// <summary>
    /// Gets the predicted level at entry in feet.
    /// </summary>
    public int EntryLevelFeet { get; init; }
}
