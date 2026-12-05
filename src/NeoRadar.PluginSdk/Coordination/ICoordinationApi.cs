using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Coordination;

/// <summary>
/// Provides access to a flight's coordination between sectors, and proposes and answers coordination as the user's own
/// coordination menus do.
/// </summary>
/// <remarks>
/// A write returns true only when the host sent it or queued it behind an earlier proposal to the same controller for the
/// same flight; the outcome arrives as an event. A write the user's own menus would not offer is refused and logged.
/// </remarks>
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

    /// <summary>
    /// Gets the live coordination proposals for a flight that the user is a party to.
    /// </summary>
    /// <returns>The proposals, or an empty list when there are none.</returns>
    IReadOnlyList<CoordinationProposal> GetProposals(string callsign);

    /// <summary>
    /// Proposes the level a flight crosses a boundary at.
    /// </summary>
    /// <param name="callsign">The flight's callsign.</param>
    /// <param name="peer">The callsign of the controller at the boundary's far end.</param>
    /// <param name="boundary">The boundary, an entry or exit from <see cref="GetSummary"/> that the user holds one end of.</param>
    /// <param name="levelFeet">The level in feet, a whole hundred from 100 to 99 900.</param>
    /// <returns>
    /// True when the proposal was sent or queued. False with nothing sent when the boundary's standing agreement already
    /// states the level, or while the other controller's proposal on this boundary awaits the user's answer: answer that
    /// with <see cref="Respond"/>, refusing with a counter to propose another level.
    /// </returns>
    bool ProposeLevel(string callsign, string peer, CoordinationBoundary boundary, int levelFeet);

    /// <summary>
    /// Proposes the fix a flight crosses a boundary at.
    /// </summary>
    /// <param name="callsign">The flight's callsign.</param>
    /// <param name="peer">The callsign of the controller at the boundary's far end.</param>
    /// <param name="boundary">The boundary, an entry or exit from <see cref="GetSummary"/> that the user holds one end of.</param>
    /// <param name="fix">The fix, one to eight letters or digits.</param>
    /// <returns>
    /// True when the proposal was sent or queued. False with nothing sent while the other controller's proposal on this
    /// boundary awaits the user's answer: answer that with <see cref="Respond"/>, refusing with a counter to propose
    /// another fix.
    /// </returns>
    bool ProposePoint(string callsign, string peer, CoordinationBoundary boundary, string fix);

    /// <summary>
    /// Picks a flight's next controller: the tracking controller proposes it, anyone else asks the tracking controller.
    /// </summary>
    /// <param name="callsign">The flight's callsign.</param>
    /// <param name="nextController">An online controller's callsign, <c>UNICOM</c>, or <c>reset</c> from the tracking controller.</param>
    /// <returns>True when the pick was sent, or applied on this client alone.</returns>
    bool ProposeNextController(string callsign, string nextController);

    /// <summary>
    /// Answers a proposal that awaits the user's answer; the first answer from the user's screen or any plugin wins.
    /// </summary>
    /// <param name="proposalIdentifier">The proposal's identifier.</param>
    /// <param name="accept">True to accept; false to refuse, which a counter requires.</param>
    /// <param name="counterLevelFeet">A counter level in feet for a level proposal, a whole hundred from 100 to 99 900.</param>
    /// <param name="counterFix">A counter fix for a point proposal, one to eight letters or digits.</param>
    /// <remarks>A proposal that is itself a counter takes no counter: refuse it, then propose afresh.</remarks>
    /// <returns>True when the answer was sent.</returns>
    bool Respond(string proposalIdentifier, bool accept, int? counterLevelFeet = null, string? counterFix = null);

    /// <summary>
    /// Takes back a proposal the user made that still awaits an answer; an agreed proposal or skip is not taken back.
    /// </summary>
    /// <param name="proposalIdentifier">The proposal's identifier.</param>
    /// <returns>True when the proposal was withdrawn.</returns>
    bool Withdraw(string proposalIdentifier);
}
