using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Geography;

/// <summary>
/// Represents one sector of the active package.
/// </summary>
public sealed record SectorInfo
{
    /// <summary>
    /// Gets the sector's id.
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Gets the sector's frequency in kHz, or null when it has none.
    /// </summary>
    public int? FrequencyKhz { get; init; }

    /// <summary>
    /// Gets the facility the sector belongs to.
    /// </summary>
    public Controller.FacilityType Facility { get; init; } = Controller.FacilityType.OBS;

    /// <summary>
    /// Gets the volumes that make up the sector.
    /// </summary>
    public IReadOnlyList<VolumeInfo> Volumes { get; init; } = System.Array.Empty<VolumeInfo>();
}

/// <summary>
/// Represents one volume of a sector.
/// </summary>
public sealed record VolumeInfo
{
    /// <summary>
    /// Gets the volume's id.
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Gets the volume's floor in feet.
    /// </summary>
    public int FloorFeet { get; init; }

    /// <summary>
    /// Gets the volume's ceiling in feet.
    /// </summary>
    public int CeilingFeet { get; init; }

    /// <summary>
    /// Gets the ids of the positions that can own the volume, in priority order.
    /// </summary>
    public IReadOnlyList<string> Owners { get; init; } = System.Array.Empty<string>();

    /// <summary>
    /// Gets the volume's lateral boundary, with the first vertex not repeated at the end.
    /// </summary>
    /// <remarks>
    /// The boundary is the ring the client built for the volume, with its edges densified. It is empty when the volume
    /// failed to build, and when a package in an older format gave the volume no owners.
    /// </remarks>
    public IReadOnlyList<Flightplan.Position> Boundary { get; init; } = System.Array.Empty<Flightplan.Position>();
}

/// <summary>
/// Represents one controller position of the active package.
/// </summary>
public sealed record PositionInfo
{
    /// <summary>
    /// Gets the position's id.
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsign the position is logged in under.
    /// </summary>
    public string Callsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets the position's frequency in kHz, or null when it has none.
    /// </summary>
    public int? FrequencyKhz { get; init; }

    /// <summary>
    /// Gets the facility the position works.
    /// </summary>
    public Controller.FacilityType Facility { get; init; } = Controller.FacilityType.OBS;

    /// <summary>
    /// Gets the ids of the sectors the position can work.
    /// </summary>
    public IReadOnlyList<string> SectorIds { get; init; } = System.Array.Empty<string>();
}
