using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Display;

/// <summary>
/// Provides the main radar window's display settings and open profiles, the values its title bar shows and sets.
/// </summary>
/// <remarks>
/// The settings are the active profile's, so selecting another profile changes them. A setter checks its arguments and
/// that a profile is open, then applies the change on the UI thread, which raises
/// <see cref="BasePlugin.OnDisplaySettingsChanged"/> once it has.
/// </remarks>
public interface IDisplayApi
{
    /// <summary>
    /// Gets the active profile's display settings.
    /// </summary>
    /// <returns>The settings, or null when no profile is open.</returns>
    DisplaySettings? GetSettings();

    /// <summary>
    /// Gets the profiles open in the main radar window, in the order of its tabs.
    /// </summary>
    IReadOnlyList<OpenProfile> GetOpenProfiles();

    /// <summary>
    /// Sets the speed vector's unit and length.
    /// </summary>
    /// <param name="unit">Nautical miles or minutes of flight.</param>
    /// <param name="length">From 0, which hides the vector, to 99.</param>
    /// <returns>True when the change was accepted, false for an argument out of range or no open profile.</returns>
    bool SetSpeedVector(SpeedVectorUnit unit, int length);

    /// <summary>
    /// Sets the lower level filter: traffic below it is hidden.
    /// </summary>
    /// <param name="level">In hundreds of feet from 0 to 999, or null for none (ground).</param>
    /// <returns>True when the change was accepted, false for an argument out of range or no open profile.</returns>
    bool SetLowerLevel(int? level);

    /// <summary>
    /// Sets the upper level filter: traffic above it is hidden.
    /// </summary>
    /// <param name="level">In hundreds of feet from 0 to 999, or null for none (unlimited).</param>
    /// <returns>True when the change was accepted, false for an argument out of range or no open profile.</returns>
    bool SetUpperLevel(int? level);

    /// <summary>
    /// Sets the transition altitude the profile uses below which levels are altitudes.
    /// </summary>
    /// <param name="feet">From 1,000 to 25,000, a multiple of 500.</param>
    /// <returns>True when the change was accepted, false for an argument out of range or no open profile.</returns>
    bool SetTransitionAltitude(int feet);

    /// <summary>
    /// Shows or hides one kind of traffic, as the PRIM, VFR and GND buttons do.
    /// </summary>
    /// <returns>True when the change was accepted, false for an unknown filter or no open profile.</returns>
    bool SetFilter(TrafficFilter filter, bool shown);

    /// <summary>
    /// Makes an open profile the active one, as clicking its tab does.
    /// </summary>
    /// <param name="name">The profile's name as <see cref="OpenProfile.Name"/> gives it.</param>
    /// <returns>True when the change was accepted, false when no open profile has that name.</returns>
    bool SelectProfile(string name);
}
