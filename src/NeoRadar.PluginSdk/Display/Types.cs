namespace NeoRadar.PluginSdk.Display;

/// <summary>
/// Specifies the unit of the speed vector's length.
/// </summary>
public enum SpeedVectorUnit
{
    /// <summary>
    /// Nautical miles.
    /// </summary>
    NauticalMiles,

    /// <summary>
    /// Minutes of flight at the aircraft's ground speed.
    /// </summary>
    Minutes,
}

/// <summary>
/// Specifies a kind of traffic the title bar's filter buttons show or hide.
/// </summary>
public enum TrafficFilter
{
    /// <summary>
    /// Primary-only targets, the PRIM button.
    /// </summary>
    Primary,

    /// <summary>
    /// VFR traffic, the VFR button.
    /// </summary>
    Vfr,

    /// <summary>
    /// Traffic on the ground, the GND button.
    /// </summary>
    Ground,
}

/// <summary>
/// Represents the active profile's display settings as they stood when read.
/// </summary>
public sealed record DisplaySettings
{
    /// <summary>
    /// Gets the active profile's name.
    /// </summary>
    public string ProfileName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the speed vector's unit.
    /// </summary>
    public SpeedVectorUnit SpeedVectorUnit { get; init; }

    /// <summary>
    /// Gets the speed vector's length in <see cref="SpeedVectorUnit"/>; 0 hides it.
    /// </summary>
    public int SpeedVectorLength { get; init; }

    /// <summary>
    /// Gets the lower level filter in hundreds of feet, or null for none (ground).
    /// </summary>
    public int? LowerLevel { get; init; }

    /// <summary>
    /// Gets the upper level filter in hundreds of feet, or null for none (unlimited).
    /// </summary>
    public int? UpperLevel { get; init; }

    /// <summary>
    /// Gets whether the level filters are lifted for now, as the Clear Altitude Filters action does; the two levels are
    /// then the ones that come back.
    /// </summary>
    public bool LevelFiltersCleared { get; init; }

    /// <summary>
    /// Gets the transition altitude in feet.
    /// </summary>
    public int TransitionAltitudeFeet { get; init; }

    /// <summary>
    /// Gets whether primary-only targets are shown.
    /// </summary>
    public bool PrimaryShown { get; init; }

    /// <summary>
    /// Gets whether VFR traffic is shown.
    /// </summary>
    public bool VfrShown { get; init; }

    /// <summary>
    /// Gets whether traffic on the ground is shown.
    /// </summary>
    public bool GroundShown { get; init; }
}

/// <summary>
/// Represents one profile open in the main radar window, one of its tabs.
/// </summary>
public sealed record OpenProfile
{
    /// <summary>
    /// Gets the profile's name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets whether it is the active profile, the one the radar shows.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets whether it is the main profile, the first tab, which cannot be closed.
    /// </summary>
    public bool IsMain { get; init; }
}
