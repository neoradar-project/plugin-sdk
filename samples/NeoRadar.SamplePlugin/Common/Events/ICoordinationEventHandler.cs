using NeoRadar.PluginSdk.Coordination;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>Coordination proposal events, on client threads.</summary>
internal interface ICoordinationEventHandler
{
    void OnCoordinationProposalReceived(CoordinationProposalReceivedEvent evt) { }

    void OnCoordinationProposalAnswered(CoordinationProposalAnsweredEvent evt) { }
}
