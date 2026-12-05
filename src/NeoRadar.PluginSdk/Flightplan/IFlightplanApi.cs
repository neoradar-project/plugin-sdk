using System.Collections.Generic;
using NeoRadar.PluginSdk.Airport;

namespace NeoRadar.PluginSdk.Flightplan;

/// <summary>
/// Provides read access to filed flight plans, assigns a flight's runways and procedures, and amends and files plans.
/// </summary>
/// <remarks>Options are the client's own menus' for the origin (departure) or destination (arrival), empty when the user is
/// not ATC or another controller tracks the flight. Each assign allows five calls, then one a second and per aircraft.
/// Amend and file share three calls, then one every five seconds, and one per aircraft every ten seconds; a call spends one
/// only once it passes every check and goes to be sent. A refused call is written once in ten seconds to the plugin's log
/// with its reason.</remarks>
public interface IFlightplanApi
{
    /// <summary>
    /// Gets every filed flight plan.
    /// </summary>
    IReadOnlyList<Flightplan> GetAll();

    /// <summary>
    /// Gets a flight plan by callsign, or null when none is filed.
    /// </summary>
    Flightplan? GetByCallsign(string callsign);

    /// <summary>
    /// Gets the runways a flight can be given for departure or arrival.
    /// </summary>
    /// <returns>Every runway end at the airport, the assigned one first, then the active ones, then by name.</returns>
    IReadOnlyList<RunwayOption> GetRunwayOptions(string callsign, RunwayType type);

    /// <summary>
    /// Gets the SIDs or STARs a flight can be given off one runway.
    /// </summary>
    /// <remarks>The procedures come from the server, so with no server connection there are none.</remarks>
    /// <param name="callsign">The aircraft's callsign.</param>
    /// <param name="type">Whether to offer SIDs at the origin or STARs at the destination.</param>
    /// <param name="runway">The runway the procedure is flown from or to, such as one from <see cref="GetRunwayOptions"/>.</param>
    /// <returns>The assigned procedure first, then the suggested one, then those joining the route, then by name.</returns>
    IReadOnlyList<ProcedureOption> GetProcedureOptions(string callsign, ProcedureType type, string runway);

    /// <summary>
    /// Assigns a departure or arrival runway and sends the amended flight plan.
    /// </summary>
    /// <remarks>The runway replaces the flight's SID for a departure runway, or its STAR for an arrival runway.</remarks>
    /// <returns>False if the call was throttled, the flight cannot be given a runway, or the runway is not one of its <see cref="GetRunwayOptions"/>.</returns>
    bool AssignRunway(string callsign, RunwayType type, string runway);

    /// <summary>
    /// Assigns a SID or STAR with its runway and sends the amended flight plan.
    /// </summary>
    /// <remarks>The SID the server suggested also sets its default cleared level, as the client's SID menu does, when the
    /// flight has no cleared level yet; one already set is never changed.</remarks>
    /// <returns>False if the call was throttled, the flight cannot be given a procedure, or the procedure is not one of its <see cref="GetProcedureOptions"/> for that runway.</returns>
    bool AssignProcedure(string callsign, ProcedureType type, string procedure, string runway);

    /// <summary>
    /// Changes the given fields of a flight's plan and sends the amended plan in one message.
    /// </summary>
    /// <remarks>Any controller may amend any flight's plan, as the client's flight plan dialog may.</remarks>
    /// <param name="callsign">The aircraft's callsign.</param>
    /// <param name="amendment">The fields to change; a null member keeps the plan's value.</param>
    /// <returns>False with nothing sent if the call was throttled, the user is not connected as a controller, a field is not
    /// one the dialog takes (the log names it), no field changes the plan, the flight has no plan, the call is made while
    /// this plugin's own <see cref="BasePlugin.OnFlightplanUpdated"/> for the same flight is running, or the plan or the
    /// session changed between the checks and the send.</returns>
    bool Amend(string callsign, FlightplanAmendment amendment);

    /// <summary>
    /// Files a plan for a connected pilot who has none, sent as an amendment from the user's callsign.
    /// </summary>
    /// <param name="callsign">The pilot's callsign.</param>
    /// <param name="filing">The plan to file.</param>
    /// <returns>False with nothing sent if the call was throttled, the user is not connected as a controller, a field is not
    /// one the dialog takes (the log names it), the flight already has a plan, the callsign is not a connected pilot, the
    /// call is made while this plugin's own <see cref="BasePlugin.OnFlightplanUpdated"/> for the same flight is running, or
    /// a plan arrived or the session changed between the checks and the send.</returns>
    bool File(string callsign, FlightplanFiling filing);
}
