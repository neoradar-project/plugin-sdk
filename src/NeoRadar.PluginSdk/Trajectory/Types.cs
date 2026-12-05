using System;
using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Trajectory;

/// <summary>
/// Specifies which of a flight's predicted trajectories is meant.
/// </summary>
public enum TrajectoryProduct
{
    /// <summary>
    /// The trajectory the flight is expected to fly, from its clearances and its track.
    /// </summary>
    Expected = 0,

    /// <summary>
    /// The trajectory of the flight's planned route and levels.
    /// </summary>
    Planned = 1,

    /// <summary>
    /// The trajectory of the flight plan as filed.
    /// </summary>
    Filed = 2
}

/// <summary>
/// Specifies how far a prediction can be trusted.
/// </summary>
public enum PredictionConfidence
{
    /// <summary>
    /// The prediction follows the flight's route.
    /// </summary>
    Normal = 0,

    /// <summary>
    /// The prediction extrapolates the flight's track, as under an assigned heading.
    /// </summary>
    Reduced = 1
}

/// <summary>
/// Specifies the phase of flight at a trajectory point.
/// </summary>
public enum FlightPhase
{
    /// <summary>
    /// The phase is not known.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// The aircraft is on the ground.
    /// </summary>
    Ground = 1,

    /// <summary>
    /// The aircraft is climbing.
    /// </summary>
    Climb = 2,

    /// <summary>
    /// The aircraft is level at its cruise level.
    /// </summary>
    Cruise = 3,

    /// <summary>
    /// The aircraft is descending.
    /// </summary>
    Descent = 4
}

/// <summary>
/// Specifies why a trajectory point is in the trajectory.
/// </summary>
public enum TrajectoryPointKind
{
    /// <summary>
    /// The point the prediction starts from.
    /// </summary>
    Start = 0,

    /// <summary>
    /// A waypoint of the route.
    /// </summary>
    Waypoint = 1,

    /// <summary>
    /// The top of climb.
    /// </summary>
    TopOfClimb = 2,

    /// <summary>
    /// The top of descent.
    /// </summary>
    TopOfDescent = 3,

    /// <summary>
    /// A point where the vertical profile changes.
    /// </summary>
    ProfileBreak = 4
}

/// <summary>
/// Specifies the kind of a vertical feature in a trajectory.
/// </summary>
public enum VerticalFeatureKind
{
    /// <summary>
    /// The top of climb.
    /// </summary>
    TopOfClimb = 0,

    /// <summary>
    /// The top of descent.
    /// </summary>
    TopOfDescent = 1,

    /// <summary>
    /// A point where the aircraft levels off.
    /// </summary>
    LevelOff = 2,

    /// <summary>
    /// A point where the aircraft leaves one level for another.
    /// </summary>
    LevelChange = 3
}

/// <summary>
/// Represents one point of a predicted trajectory.
/// </summary>
/// <remarks>Coordinates are WGS84 decimal degrees.</remarks>
public sealed record TrajectoryPoint
{
    /// <summary>
    /// Gets the latitude.
    /// </summary>
    public double Latitude { get; init; }

    /// <summary>
    /// Gets the longitude.
    /// </summary>
    public double Longitude { get; init; }

    /// <summary>
    /// Gets the predicted pressure altitude in feet.
    /// </summary>
    public int PressureAltitudeFeet { get; init; }

    /// <summary>
    /// Gets the predicted time at the point, or null when the prediction gives none.
    /// </summary>
    public DateTimeOffset? TimeUtc { get; init; }

    /// <summary>
    /// Gets the phase of flight at the point.
    /// </summary>
    public FlightPhase Phase { get; init; } = FlightPhase.Unknown;

    /// <summary>
    /// Gets why the point is in the trajectory, or null when the prediction does not say.
    /// </summary>
    public TrajectoryPointKind? Kind { get; init; }

    /// <summary>
    /// Gets the point's identifier, or null when it has none.
    /// </summary>
    public string? Identifier { get; init; }
}

/// <summary>
/// Represents a change in a trajectory's vertical profile.
/// </summary>
/// <remarks>Coordinates are WGS84 decimal degrees.</remarks>
public sealed record VerticalFeature
{
    /// <summary>
    /// Gets the kind of feature.
    /// </summary>
    public VerticalFeatureKind Kind { get; init; }

    /// <summary>
    /// Gets the latitude.
    /// </summary>
    public double Latitude { get; init; }

    /// <summary>
    /// Gets the longitude.
    /// </summary>
    public double Longitude { get; init; }

    /// <summary>
    /// Gets the level at the feature in feet.
    /// </summary>
    public int LevelFeet { get; init; }

    /// <summary>
    /// Gets the predicted time at the feature.
    /// </summary>
    public DateTimeOffset TimeUtc { get; init; }
}

/// <summary>
/// Represents a flight's predicted trajectory.
/// </summary>
public sealed record Trajectory
{
    /// <summary>
    /// Gets the flight's callsign.
    /// </summary>
    public string Callsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets which of the flight's trajectories this is.
    /// </summary>
    public TrajectoryProduct Product { get; init; } = TrajectoryProduct.Expected;

    /// <summary>
    /// Gets how far the prediction can be trusted, or null when the server does not say.
    /// </summary>
    public PredictionConfidence? Confidence { get; init; }

    /// <summary>
    /// Gets when the server computed the trajectory.
    /// </summary>
    public DateTimeOffset ComputedAtUtc { get; init; }

    /// <summary>
    /// Gets the time the prediction starts from, or null when the server does not say.
    /// </summary>
    public DateTimeOffset? T0Utc { get; init; }

    /// <summary>
    /// Gets the trajectory's points in order.
    /// </summary>
    public IReadOnlyList<TrajectoryPoint> Points { get; init; } = System.Array.Empty<TrajectoryPoint>();

    /// <summary>
    /// Gets the changes in the trajectory's vertical profile in order.
    /// </summary>
    public IReadOnlyList<VerticalFeature> VerticalFeatures { get; init; } = System.Array.Empty<VerticalFeature>();
}

/// <summary>
/// Represents the predicted arrival at one waypoint of a flight's route.
/// </summary>
/// <remarks>Coordinates are WGS84 decimal degrees.</remarks>
public sealed record RouteEta
{
    /// <summary>
    /// Gets the waypoint's identifier.
    /// </summary>
    public string Identifier { get; init; } = string.Empty;

    /// <summary>
    /// Gets the waypoint's latitude.
    /// </summary>
    public double Latitude { get; init; }

    /// <summary>
    /// Gets the waypoint's longitude.
    /// </summary>
    public double Longitude { get; init; }

    /// <summary>
    /// Gets the predicted time at the waypoint, or null when the prediction gives none.
    /// </summary>
    public DateTimeOffset? EtaUtc { get; init; }

    /// <summary>
    /// Gets the level planned at the waypoint in feet, or null when none is planned.
    /// </summary>
    public int? PlannedLevelFeet { get; init; }
}
