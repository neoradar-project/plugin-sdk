using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Airport;
using NeoRadar.PluginSdk.Flightplan;
using NeoRadar.PluginSdk.Focus;
using NeoRadar.SamplePlugin.Common;
using NeoRadar.SamplePlugin.Common.Events;
using NeoRadar.SamplePlugin.FlightAssignment.Events;

namespace NeoRadar.SamplePlugin.FlightAssignment;

/// <summary>Each flight assignment demo: the guards (a selected flight, an option, Demo writes), then the call, then the list.</summary>
internal sealed class FlightAssignmentActions : IFlightAssignment
{
    private readonly IFocusApi _focus;
    private readonly IFlightplanApi _flightplans;
    private readonly DemoWritesGate _gate;
    private readonly IPluginEventBus _bus;
    private readonly RecentLines _results = new(4);

    public FlightAssignmentActions(IFocusApi focus, IFlightplanApi flightplans, DemoWritesGate gate, IPluginEventBus bus)
    {
        _focus = focus;
        _flightplans = flightplans;
        _gate = gate;
        _bus = bus;
    }

    public void ListOptions()
    {
        string callsign = _focus.GetSelectedPlanCallsign();
        List<string> lines = new();
        if (callsign.Length == 0)
        {
            lines.Add("Select an aircraft on the radar to see what it can be given.");
        }
        else
        {
            lines.Add($"Departure runways: {Describe(_flightplans.GetRunwayOptions(callsign, RunwayType.Departure))}");
            lines.Add($"Arrival runways: {Describe(_flightplans.GetRunwayOptions(callsign, RunwayType.Arrival))}");
            string? runway = DepartureRunwayOf(callsign);
            lines.Add(runway is null
                ? "SIDs: no departure runway to fly one from"
                : $"SIDs off {runway}: {Describe(_flightplans.GetProcedureOptions(callsign, ProcedureType.Sid, runway))}");
        }

        lines.AddRange(_results.Snapshot());
        _bus.Publish(new FlightAssignmentListed(lines));
    }

    public void AssignDepartureRunway() => OnSelected("AssignRunway", callsign =>
    {
        RunwayOption? next = _flightplans.GetRunwayOptions(callsign, RunwayType.Departure).FirstOrDefault(o => !o.Assigned);
        if (next is null) return (null, false);
        return (next.Runway, _flightplans.AssignRunway(callsign, RunwayType.Departure, next.Runway));
    });

    public void AssignSid() => OnSelected("AssignProcedure", callsign =>
    {
        if (DepartureRunwayOf(callsign) is not string runway) return (null, false);
        ProcedureOption? next = _flightplans.GetProcedureOptions(callsign, ProcedureType.Sid, runway).FirstOrDefault(o => !o.Assigned);
        if (next is null) return (null, false);
        return ($"{next.Name}/{runway}", _flightplans.AssignProcedure(callsign, ProcedureType.Sid, next.Name, runway));
    });

    // The assigned departure runway, else the first active one, else the first the airport has.
    private string? DepartureRunwayOf(string callsign)
    {
        IReadOnlyList<RunwayOption> options = _flightplans.GetRunwayOptions(callsign, RunwayType.Departure);
        return (options.FirstOrDefault(o => o.Assigned) ?? options.FirstOrDefault(o => o.Active) ?? options.FirstOrDefault())?.Runway;
    }

    private void OnSelected(string what, Func<string, (string? Choice, bool Applied)> write)
    {
        string callsign = _focus.GetSelectedPlanCallsign();
        if (callsign.Length == 0)
        {
            _results.Add($"{what}: no aircraft selected");
        }
        else if (!_gate.IsOpen)
        {
            _results.Add($"{what}: tick Demo writes first; nothing was changed");
        }
        else
        {
            (string? choice, bool applied) = write(callsign);
            _results.Add(choice is null
                ? $"{what} {callsign}: nothing to offer"
                : $"{what} {callsign} {choice}: {(applied ? "applied" : "refused")}");
        }

        ListOptions();
    }

    private static string Describe(IReadOnlyList<RunwayOption> options)
        => options.Count == 0 ? "none" : string.Join(" ", options.Select(o => o.Runway + Marks(o.Assigned, o.Active, "active")));

    private static string Describe(IReadOnlyList<ProcedureOption> options)
        => options.Count == 0 ? "none" : string.Join(" ", options.Select(o => o.Name + Marks(o.Assigned, o.Suggested, "suggested")));

    private static string Marks(bool assigned, bool other, string otherName)
    {
        List<string> marks = new();
        if (assigned) marks.Add("assigned");
        if (other) marks.Add(otherName);
        return marks.Count == 0 ? string.Empty : $" ({string.Join(", ", marks)})";
    }
}
