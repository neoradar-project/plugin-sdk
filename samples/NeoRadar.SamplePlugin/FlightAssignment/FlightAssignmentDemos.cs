using System;
using System.Collections.Generic;
using NeoRadar.SamplePlugin.Common.Events;
using NeoRadar.SamplePlugin.FlightAssignment.Events;
using NeoRadar.SamplePlugin.Showcase;

namespace NeoRadar.SamplePlugin.FlightAssignment;

/// <summary>The runways and procedures page's demos, and its readout of the selected flight's options.</summary>
internal sealed class FlightAssignmentDemos : IShowcaseDemos
{
    private readonly IFlightAssignment _assignment;
    private readonly IPluginEventBus _bus;
    private readonly ShowcaseWindow _window;

    public FlightAssignmentDemos(IFlightAssignment assignment, IPluginEventBus bus, ShowcaseWindow window)
    {
        _assignment = assignment;
        _bus = bus;
        _window = window;
    }

    public IReadOnlyList<ShowcaseDemo> Demos =>
    [
        new("ListAssignmentOptions", _assignment.ListOptions),
        new("AssignDepartureRunway", _assignment.AssignDepartureRunway),
        new("AssignSid", _assignment.AssignSid),
    ];

    public IReadOnlyList<IDisposable> ShowReports() => [_bus.Subscribe<FlightAssignmentListed>(e => _window.ShowReadout(ShowcaseGuide.FlightAssignment, e.Lines))];
}
