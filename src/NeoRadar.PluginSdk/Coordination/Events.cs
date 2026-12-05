namespace NeoRadar.PluginSdk.Coordination;

/// <summary>
/// Represents a coordination proposal arriving that awaits the user's answer.
/// </summary>
/// <param name="Proposal">The proposal.</param>
public sealed record CoordinationProposalReceivedEvent(CoordinationProposal Proposal);

/// <summary>
/// Represents the other controller answering one of the user's coordination proposals.
/// </summary>
/// <param name="Proposal">The user's proposal as answered.</param>
/// <param name="Accepted">True when the proposal was accepted.</param>
/// <param name="Counter">The other controller's counter proposal, or null when the answer carried none.</param>
public sealed record CoordinationProposalAnsweredEvent(CoordinationProposal Proposal, bool Accepted, CoordinationProposal? Counter);
