using System;
using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Coordination;

/// <summary>
/// Specifies where a coordination level comes from.
/// </summary>
public enum CoordinationLevelSource
{
    /// <summary>
    /// The level is computed from the flight's prediction.
    /// </summary>
    Computed = 0,

    /// <summary>
    /// The level is the flight's planned level.
    /// </summary>
    Planned = 1,

    /// <summary>
    /// The level is set by a standing agreement between the sectors.
    /// </summary>
    Agreed = 2,

    /// <summary>
    /// The level was negotiated between the controllers.
    /// </summary>
    Negotiated = 3
}

/// <summary>
/// Represents a flight's crossing from one sector into the next.
/// </summary>
/// <remarks>Coordinates are WGS84 decimal degrees.</remarks>
public sealed record CoordinationBoundary
{
    /// <summary>
    /// Gets the id of the sector the flight leaves.
    /// </summary>
    public string FromSectorId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsign of the controller working the sector the flight leaves, or empty when nobody works it.
    /// </summary>
    public string FromOwnerCallsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets the id of the sector the flight enters, or empty when it leaves its last predicted sector with none after it.
    /// </summary>
    public string ToSectorId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsign of the controller working the sector the flight enters, or empty when nobody works it.
    /// </summary>
    public string ToOwnerCallsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets the coordination fix, or empty when there is none.
    /// </summary>
    /// <remarks>Empty when the crossing is neither shown nor held by a receiver.</remarks>
    public string Fix { get; init; } = string.Empty;

    /// <summary>
    /// Gets the agreed level in feet, or null when none is agreed.
    /// </summary>
    /// <remarks>Null when the crossing is neither shown nor held by a receiver.</remarks>
    public int? AgreedLevelFeet { get; init; }

    /// <summary>
    /// Gets the predicted level at the crossing in feet.
    /// </summary>
    public int PredictedLevelFeet { get; init; }

    /// <summary>
    /// Gets the predicted time of the crossing, or null when the prediction gives none.
    /// </summary>
    public DateTimeOffset? TimeUtc { get; init; }

    /// <summary>
    /// Gets where the coordination level comes from.
    /// </summary>
    /// <remarks><see cref="CoordinationLevelSource.Computed"/> when the crossing is neither shown nor held by a receiver.</remarks>
    public CoordinationLevelSource LevelSource { get; init; } = CoordinationLevelSource.Computed;

    /// <summary>
    /// Gets a value indicating whether exactly one side of the crossing is the user's, and the two sides are not one controller.
    /// </summary>
    public bool IsShown { get; init; }

    /// <summary>
    /// Gets a value indicating whether a controller other than the sender holds the receiving side.
    /// </summary>
    public bool IsReceiverHeld { get; init; }

    /// <summary>
    /// Gets the crossing's latitude.
    /// </summary>
    public double Latitude { get; init; }

    /// <summary>
    /// Gets the crossing's longitude.
    /// </summary>
    public double Longitude { get; init; }

    /// <summary>
    /// Gets a value indicating whether the crossing is through a floor or ceiling, so the geometry cannot name the next sector.
    /// </summary>
    public bool IsVertical { get; init; }
}

/// <summary>
/// Represents where a flight is in the sector sequence and how it is coordinated.
/// </summary>
public sealed record CoordinationSummary
{
    /// <summary>
    /// Gets the id of the sector the flight is in, or empty when it is in none.
    /// </summary>
    public string CurrentSectorId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsign of the controller working the current sector, or empty when nobody works it.
    /// </summary>
    public string CurrentOwnerCallsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets the coordination entry point into the user's airspace, or null when there is none.
    /// </summary>
    public CoordinationBoundary? Entry { get; init; }

    /// <summary>
    /// Gets the coordination exit point from the user's airspace, or null when there is none.
    /// </summary>
    public CoordinationBoundary? Exit { get; init; }

    /// <summary>
    /// Gets the callsign of the next controller, or empty when none is known.
    /// </summary>
    public string NextOwnerCallsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsigns of the controllers the flight is predicted to reach, in order.
    /// </summary>
    public IReadOnlyList<string> UpcomingControllers { get; init; } = System.Array.Empty<string>();

    /// <summary>
    /// Gets the point where the flight leaves the FIR, or empty when none is known.
    /// </summary>
    public string FirExitPoint { get; init; } = string.Empty;

    /// <summary>
    /// Gets the predicted time the flight leaves the FIR, or null when none is known.
    /// </summary>
    public DateTimeOffset? FirExitTimeUtc { get; init; }
}
