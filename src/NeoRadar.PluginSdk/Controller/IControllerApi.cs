using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Controller;

/// <summary>
/// Provides read access to connected controllers.
/// </summary>
public interface IControllerApi
{
    /// <summary>
    /// Gets every connected controller.
    /// </summary>
    IReadOnlyList<Controller> GetAll();

    /// <summary>
    /// Gets a controller by callsign, or null when it is not connected.
    /// </summary>
    /// <remarks>The user's own position is not included.</remarks>
    Controller? GetByCallsign(string callsign);

    /// <summary>
    /// Gets the connected controller working a package position, or null when nobody works it.
    /// </summary>
    /// <remarks>The user's own position is not included, as in <see cref="GetByCallsign"/>.</remarks>
    Controller? GetByPositionId(string positionId);
}
