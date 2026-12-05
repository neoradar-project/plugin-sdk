using NeoRadar.PluginSdk.Trajectory;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>Predicted trajectory events from the NeoRadar server, on client threads.</summary>
internal interface ITrajectoryEventHandler
{
    void OnTrajectoryUpdated(TrajectoryUpdatedEvent evt) { }
}
