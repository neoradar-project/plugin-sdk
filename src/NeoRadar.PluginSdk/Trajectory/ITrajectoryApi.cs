using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Trajectory;

/// <summary>
/// Provides read access to the trajectories and route ETAs the NeoRadar server predicts.
/// </summary>
/// <remarks>Without the server every query returns null or empty and every interest request is refused.</remarks>
public interface ITrajectoryApi
{
    /// <summary>
    /// Gets a flight's current trajectory of the given product, or null when there is none.
    /// </summary>
    /// <remarks>
    /// A trajectory the server sent for a flight held by interest stays readable for up to 30 seconds after the server
    /// stops sending, the time the client takes to call the server gone.
    /// </remarks>
    Trajectory? GetTrajectory(string callsign, TrajectoryProduct product);

    /// <summary>
    /// Gets the ETA at each waypoint of a flight's route, in route order.
    /// </summary>
    /// <remarks>
    /// The waypoints come from the expected product the server predicts. A flight held by interest that has no expected
    /// product of its own reads them from its trajectory along the flight plan's route instead, with no planned level.
    /// </remarks>
    /// <returns>The waypoints, or empty when the flight has no route or no prediction.</returns>
    IReadOnlyList<RouteEta> GetRouteEtas(string callsign);

    /// <summary>
    /// Asks the server to compute a flight the user neither owns nor is near.
    /// </summary>
    /// <remarks>A plugin holds at most 32 flights at once, and every one it holds is released when it unloads.</remarks>
    /// <returns><c>true</c> when the flight is held, already or now; <c>false</c> when the request is refused.</returns>
    bool RequestInterest(string callsign);

    /// <summary>
    /// Releases a flight this plugin asked the server to compute.
    /// </summary>
    /// <returns><c>true</c> when the flight was held and is now released; <c>false</c> when it was not held.</returns>
    bool ReleaseInterest(string callsign);
}
