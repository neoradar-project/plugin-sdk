namespace NeoRadar.PluginSdk.Flightplan;

/// <summary>
/// Represents the fields of a flight plan to send; a null member keeps the held plan's value, or is blank where no plan is held.
/// </summary>
/// <remarks>
/// Each member takes what the client's flight plan dialog takes in its box. The airports, aircraft type and wake category
/// are read as capitals; the route and remarks are sent as given. With no plan held, the flight rules, aircraft type,
/// origin, destination, true airspeed and cruise level are required, as the dialog requires them, and the equipment and
/// transponder codes are sent as Z. The callsign, the equipment and transponder codes, the actual off-block time, the time
/// en route and the endurance are not the user's to change.
/// </remarks>
public sealed record FlightplanFields
{
    /// <summary>
    /// Gets the route, at most 16 384 bytes in UTF-8 and 2 048 words.
    /// </summary>
    public string? Route { get; init; }

    /// <summary>
    /// Gets the requested cruise level in feet, 1 to 99 999.
    /// </summary>
    public int? CruiseLevelFeet { get; init; }

    /// <summary>
    /// Gets the departure airport, one to four letters or digits.
    /// </summary>
    public string? Origin { get; init; }

    /// <summary>
    /// Gets the destination airport, one to four letters or digits.
    /// </summary>
    public string? Destination { get; init; }

    /// <summary>
    /// Gets the alternate airport, up to four letters or digits, or empty for none.
    /// </summary>
    public string? Alternate { get; init; }

    /// <summary>
    /// Gets the aircraft type designator, one to four letters or digits.
    /// </summary>
    public string? AircraftType { get; init; }

    /// <summary>
    /// Gets the ICAO wake turbulence category, J, H, M or L, or empty when it is not known.
    /// </summary>
    public string? WakeCategory { get; init; }

    /// <summary>
    /// Gets the planned true airspeed in knots, 1 to 999.
    /// </summary>
    public int? TrueAirspeedKnots { get; init; }

    /// <summary>
    /// Gets the estimated off-block time as HHmm, one to four digits from 0000 to 2359, or empty for none.
    /// </summary>
    public string? Eobt { get; init; }

    /// <summary>
    /// Gets the flight rules the plan is filed under.
    /// </summary>
    public FlightRule? FlightRule { get; init; }

    /// <summary>
    /// Gets the remarks, at most 4 096 bytes in UTF-8 with the pilot's voice marker, which replaces any /V/, /R/ or /T/ in them.
    /// </summary>
    public string? Remarks { get; init; }
}
