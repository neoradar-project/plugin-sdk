namespace NeoRadar.PluginSdk.Weather;

/// <summary>
/// Provides read access to the weather the client holds.
/// </summary>
public interface IWeatherApi
{
    /// <summary>
    /// Gets the METAR the client holds for an airport, or null when it holds none.
    /// </summary>
    /// <remarks>The call never fetches a METAR.</remarks>
    Metar? GetMetar(string icao);

    /// <summary>
    /// Gets the QNH that applies at a point, or null when the client holds none.
    /// </summary>
    /// <param name="latitude">The latitude in decimal degrees.</param>
    /// <param name="longitude">The longitude in decimal degrees.</param>
    QnhReading? GetQnhAt(double latitude, double longitude);

    /// <summary>
    /// Gets the transition altitude that applies at a point.
    /// </summary>
    /// <remarks>
    /// The first transition altitude area holding the point answers. The areas are the NeoRadar server's reference data,
    /// kept from the last copy the server sent while it is away. Outside every area the main window's profile answers,
    /// and with no profile the default of 6000 feet.
    /// </remarks>
    /// <param name="latitude">The latitude in decimal degrees.</param>
    /// <param name="longitude">The longitude in decimal degrees.</param>
    /// <returns>The transition altitude in feet, or null when a coordinate is not a number or the client cannot answer.</returns>
    int? GetTransitionAltitudeAt(double latitude, double longitude);

    /// <summary>
    /// Gets an airport's transition level.
    /// </summary>
    /// <returns>The flight level number, or null without the NeoRadar server.</returns>
    int? GetTransitionLevel(string icao);
}
