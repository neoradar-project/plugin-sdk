using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Sector;

/// <summary>
/// Provides read access to the sectors a flight is predicted to cross.
/// </summary>
public interface ISectorApi
{
    /// <summary>
    /// Gets the sectors a flight is predicted to cross, in route order.
    /// </summary>
    /// <returns>The sectors, or empty when the flight has no prediction.</returns>
    IReadOnlyList<PredictedSector> GetSequence(string callsign);
}
