using System;

namespace NeoRadar.PluginSdk.Coordination;

/// <summary>
/// Specifies what a coordination proposal negotiates.
/// </summary>
public enum CoordinationProposalKind
{
    /// <summary>
    /// The level the flight crosses the boundary at.
    /// </summary>
    Level = 0,

    /// <summary>
    /// The fix the flight crosses the boundary at.
    /// </summary>
    Point = 1,

    /// <summary>
    /// The controller who gets the flight next.
    /// </summary>
    NextController = 2
}

/// <summary>
/// Specifies which end of a boundary is the user's.
/// </summary>
public enum CoordinationSide
{
    /// <summary>
    /// The flight enters the user's airspace across the boundary.
    /// </summary>
    Entry = 0,

    /// <summary>
    /// The flight leaves the user's airspace across the boundary.
    /// </summary>
    Exit = 1
}

/// <summary>
/// Specifies where a coordination proposal stands.
/// </summary>
public enum CoordinationProposalStatus
{
    /// <summary>
    /// The proposal awaits the other controller's answer.
    /// </summary>
    Proposed = 0,

    /// <summary>
    /// The proposal was accepted.
    /// </summary>
    Accepted = 1,

    /// <summary>
    /// The proposal was refused.
    /// </summary>
    Refused = 2
}

/// <summary>
/// Represents a coordination proposal the user is a party to.
/// </summary>
/// <remarks>A withdrawn, lapsed or superseded proposal is no longer listed.</remarks>
public sealed record CoordinationProposal
{
    /// <summary>
    /// Gets the identifier that answers or withdraws the proposal.
    /// </summary>
    public string ProposalIdentifier { get; init; } = string.Empty;

    /// <summary>
    /// Gets the flight's callsign.
    /// </summary>
    public string Callsign { get; init; } = string.Empty;

    /// <summary>
    /// Gets what the proposal negotiates.
    /// </summary>
    public CoordinationProposalKind Kind { get; init; } = CoordinationProposalKind.Level;

    /// <summary>
    /// Gets which end of the boundary is the user's, or null on a next controller proposal, which sits on no boundary.
    /// </summary>
    public CoordinationSide? Side { get; init; }

    /// <summary>
    /// Gets where the proposal stands.
    /// </summary>
    public CoordinationProposalStatus Status { get; init; } = CoordinationProposalStatus.Proposed;

    /// <summary>
    /// Gets the proposed fix, or empty unless the proposal is a point proposal.
    /// </summary>
    public string Fix { get; init; } = string.Empty;

    /// <summary>
    /// Gets the proposed level in feet, the level that stands on a point proposal, or null when there is none.
    /// </summary>
    public int? LevelFeet { get; init; }

    /// <summary>
    /// Gets the callsign of the controller who made the proposal.
    /// </summary>
    public string ProposedBy { get; init; } = string.Empty;

    /// <summary>
    /// Gets the callsign of the controller the proposal is addressed to.
    /// </summary>
    public string RoutedTo { get; init; } = string.Empty;

    /// <summary>
    /// Gets the proposed next controller, or empty unless the proposal is a next controller proposal.
    /// </summary>
    /// <remarks><c>UNICOM</c> asks for no next controller.</remarks>
    public string NextController { get; init; } = string.Empty;

    /// <summary>
    /// Gets the identifier of the proposal this one counters, or empty on a first proposal.
    /// </summary>
    public string CountersProposalIdentifier { get; init; } = string.Empty;

    /// <summary>
    /// Gets when the proposal was made.
    /// </summary>
    public DateTimeOffset ProposedAtUtc { get; init; }

    /// <summary>
    /// Gets the callsign of the controller who answered, or empty while the proposal is open.
    /// </summary>
    public string DecidedBy { get; init; } = string.Empty;
}
