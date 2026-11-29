using System.Collections.Generic;
using NeoRadar.PluginSdk.Airport;
using NeoRadar.PluginSdk.Flightplan;
using NeoRadar.SamplePlugin.Common;
using NeoRadar.SamplePlugin.Common.Events;
using NeoRadar.SamplePlugin.FlightAssignment;
using NeoRadar.SamplePlugin.FlightAssignment.Events;
using NeoRadar.SamplePlugin.Tests.Fakes;
using Xunit;

namespace NeoRadar.SamplePlugin.Tests.FlightAssignment;

public sealed class FlightAssignmentActionsTests
{
    private readonly FakeCoreApi _core = new();
    private readonly DemoWritesGate _gate = new();
    private readonly PluginEventBus _bus;
    private readonly FlightAssignmentActions _actions;
    private IReadOnlyList<string> _listed = [];

    public FlightAssignmentActionsTests()
    {
        _core.FocusFake.Selected = "BAW1";
        _core.FlightplanFake.Runways.AddRange([new RunwayOption("27R", true, true), new RunwayOption("09L", false, false)]);
        _core.FlightplanFake.Procedures.AddRange([new ProcedureOption("MAXIT1F", true, false), new ProcedureOption("CPT3F", false, true)]);
        _bus = new PluginEventBus(_core.LoggerFake);
        _bus.Subscribe<FlightAssignmentListed>(e => _listed = e.Lines);
        _actions = new FlightAssignmentActions(_core.FocusFake, _core.FlightplanFake, _gate, _bus);
    }

    [Fact]
    public void AnAssign_BeforeDemoWrites_CallsNothing()
    {
        _actions.AssignDepartureRunway();
        _actions.AssignSid();

        Assert.Empty(_core.FlightplanFake.RunwaysAssigned);
        Assert.Empty(_core.FlightplanFake.ProceduresAssigned);
    }

    [Fact]
    public void AnAssign_WithDemoWrites_GivesTheFirstOptionNotAlreadyGiven()
    {
        _gate.Set(true);

        _actions.AssignDepartureRunway();
        _actions.AssignSid();

        Assert.Equal([("BAW1", RunwayType.Departure, "09L")], _core.FlightplanFake.RunwaysAssigned);
        Assert.Equal([("BAW1", ProcedureType.Sid, "CPT3F", "27R")], _core.FlightplanFake.ProceduresAssigned);
    }

    [Fact]
    public void TheList_MarksTheAssignedActiveAndSuggestedOptions()
    {
        _actions.ListOptions();

        Assert.Equal("Departure runways: 27R (assigned, active) 09L", _listed[0]);
        Assert.Equal("SIDs off 27R: MAXIT1F (assigned) CPT3F (suggested)", _listed[2]);
    }

    [Fact]
    public void NoAircraftSelected_AssignsNothing()
    {
        _core.FocusFake.Selected = null;
        _gate.Set(true);

        _actions.AssignDepartureRunway();

        Assert.Empty(_core.FlightplanFake.RunwaysAssigned);
    }
}
