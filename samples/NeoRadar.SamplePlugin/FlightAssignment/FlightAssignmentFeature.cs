using NeoRadar.PluginSdk.Flightplan;
using NeoRadar.PluginSdk.Focus;
using NeoRadar.SamplePlugin.Common;
using NeoRadar.SamplePlugin.Common.Events;

namespace NeoRadar.SamplePlugin.FlightAssignment;

/// <summary>The runways and SIDs the selected flight can be given, as the client's own menus offer them, and giving one.</summary>
internal sealed class FlightAssignmentFeature : IFeature, IFlightAssignment
{
    private readonly FlightAssignmentActions _actions;

    public FlightAssignmentFeature(IFocusApi focus, IFlightplanApi flightplans, DemoWritesGate gate, IPluginEventBus bus)
        => _actions = new FlightAssignmentActions(focus, flightplans, gate, bus);

    public void Initialize()
    {
    }

    public void Shutdown()
    {
    }

    public void ListOptions() => _actions.ListOptions();

    public void AssignDepartureRunway() => _actions.AssignDepartureRunway();

    public void AssignSid() => _actions.AssignSid();
}
