namespace NeoRadar.PluginSdk.Coordination;

/// <summary>
/// Provides read access to a flight's coordination between sectors.
/// </summary>
public interface ICoordinationApi
{
    /// <summary>
    /// Gets a flight's coordination summary, or null when the flight has none.
    /// </summary>
    /// <remarks>
    /// The summary stays readable for up to 30 seconds after the NeoRadar server stops sending, the time the client
    /// takes to call the server gone.
    /// </remarks>
    CoordinationSummary? GetSummary(string callsign);
}
