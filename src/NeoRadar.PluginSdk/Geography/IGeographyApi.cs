using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Geography;

/// <summary>
/// Provides read access to the active package's sectors, positions and fixes.
/// </summary>
/// <remarks>Every call returns empty or null when no package is loaded or nothing matches.</remarks>
public interface IGeographyApi
{
    /// <summary>
    /// Gets every sector the active package defines.
    /// </summary>
    IReadOnlyList<SectorInfo> GetSectors();

    /// <summary>
    /// Gets every controller position the active package defines.
    /// </summary>
    IReadOnlyList<PositionInfo> GetPositions();

    /// <summary>
    /// Finds the named point (fix, navaid or airport) nearest a reference point: the position a controller means by the name.
    /// </summary>
    /// <remarks>
    /// The package's point layers are searched before the navdata. With no reference, or only half of one, the user's
    /// own position is the reference; with no own position either, as before connecting, the call returns null.
    /// For a navaid's frequency and other details, use <see cref="Navdata.INavdataApi.GetNavaids"/>.
    /// </remarks>
    /// <param name="identifier">The fix's identifier.</param>
    /// <param name="nearLatitude">The reference latitude in decimal degrees.</param>
    /// <param name="nearLongitude">The reference longitude in decimal degrees.</param>
    /// <returns>The fix's position, or null when nothing matches.</returns>
    Flightplan.Position? FindFix(string identifier, double? nearLatitude = null, double? nearLongitude = null);
}
