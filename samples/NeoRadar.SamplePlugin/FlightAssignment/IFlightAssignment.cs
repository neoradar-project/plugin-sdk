namespace NeoRadar.SamplePlugin.FlightAssignment;

/// <summary>The flight assignment demos; each acts on the selected aircraft, and its writes need Demo writes.</summary>
internal interface IFlightAssignment
{
    void ListOptions();

    void AssignDepartureRunway();

    void AssignSid();
}
