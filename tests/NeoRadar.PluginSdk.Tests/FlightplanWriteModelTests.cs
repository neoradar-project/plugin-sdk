using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NeoRadar.PluginSdk.Flightplan;
using Xunit;

namespace NeoRadar.PluginSdk.Tests;

// A plugin writes only what the client's flight plan dialog lets the user write, and never the callsign.
public sealed class FlightplanWriteModelTests
{
    private static readonly string[] s_dialogFields =
    [
        "AircraftType", "Alternate", "CruiseLevelFeet", "Destination", "Eobt", "FlightRule", "Origin", "Remarks", "Route",
        "TrueAirspeedKnots", "WakeCategory",
    ];

    [Theory]
    [InlineData(typeof(FlightplanAmendment))]
    [InlineData(typeof(FlightplanFiling))]
    public void AWriteRecord_CarriesTheDialogsFieldsAndNoOther(Type record)
    {
        string[] members = record.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(s_dialogFields, members);
    }

    // The dialog copies the equipment and transponder codes from the held plan and has no box for either.
    [Theory]
    [InlineData("Callsign")]
    [InlineData("Equipment")]
    [InlineData("TransponderEquipment")]
    [InlineData("Aobt")]
    [InlineData("FlightTimeHours")]
    [InlineData("FlightTimeMinutes")]
    [InlineData("FuelTimeHours")]
    [InlineData("FuelTimeMinutes")]
    public void NoWriteRecord_CarriesTheCallsignTheEquipmentTheOffBlockTimeTheTimeEnRouteOrTheEndurance(string member)
    {
        Assert.Null(typeof(FlightplanAmendment).GetProperty(member));
        Assert.Null(typeof(FlightplanFiling).GetProperty(member));
    }

    [Fact]
    public void AnAmendment_ChangesNothingByDefault()
    {
        FlightplanAmendment amendment = new();

        Assert.All(typeof(FlightplanAmendment).GetProperties(), p => Assert.Null(p.GetValue(amendment)));
    }

    [Fact]
    public void AFiling_RequiresTheDialogsRequiredBoxes()
    {
        string[] required = typeof(FlightplanFiling).GetProperties()
            .Where(p => p.IsDefined(typeof(RequiredMemberAttribute)))
            .Select(p => p.Name).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(["AircraftType", "CruiseLevelFeet", "Destination", "FlightRule", "Origin", "TrueAirspeedKnots"], required);
    }

    // The values cross the plugin ABI as integers.
    [Fact]
    public void FlightplanChangeSource_ValuesArePinned()
    {
        Assert.Equal(0, (int)FlightplanChangeSource.Network);
        Assert.Equal(1, (int)FlightplanChangeSource.Server);
        Assert.Equal(2, (int)FlightplanChangeSource.Controller);
        Assert.Equal(3, (int)FlightplanChangeSource.Plugin);
    }

    [Fact]
    public void AnUpdateBuiltPositionally_ReadsAsANetworkChange_WithNoName()
    {
        FlightplanUpdatedEvent evt = new("BAW1", "EGLL", "LFPG", new Route(), "A320", "35000", "I");

        Assert.Equal(FlightplanChangeSource.Network, evt.ChangedBy);
        Assert.Equal(string.Empty, evt.ChangedByName);
    }
}
