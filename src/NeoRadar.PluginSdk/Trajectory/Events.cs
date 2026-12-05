namespace NeoRadar.PluginSdk.Trajectory;

/// <summary>
/// Represents a flight's predicted trajectory being replaced.
/// </summary>
/// <param name="Callsign">The flight's callsign.</param>
public sealed record TrajectoryUpdatedEvent(string Callsign);
