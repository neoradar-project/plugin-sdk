using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NeoRadar.PluginSdk.Flightplan;
using Xunit;

namespace NeoRadar.PluginSdk.Tests;

// A plugin sends only what the client's flight plan dialog lets the user write, and never the callsign.
public sealed class FlightplanWriteModelTests
{
    private static readonly string[] s_dialogFields =
    [
        "AircraftType", "Alternate", "CruiseLevelFeet", "Destination", "Eobt", "FlightRule", "Origin", "Remarks", "Route",
        "TrueAirspeedKnots", "WakeCategory",
    ];

    [Fact]
    public void TheFields_CarryTheDialogsFieldsAndNoOther()
    {
        string[] members = typeof(FlightplanFields).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).Order(StringComparer.Ordinal).ToArray();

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
    public void TheFields_CarryNoCallsignEquipmentOffBlockTimeTimeEnRouteOrEndurance(string member)
    {
        Assert.Null(typeof(FlightplanFields).GetProperty(member));
    }

    [Fact]
    public void TheFields_KeepEveryHeldValueByDefault()
    {
        FlightplanFields fields = new();

        Assert.All(typeof(FlightplanFields).GetProperties(), p => Assert.Null(p.GetValue(fields)));
    }

    // A plugin may name only the fields it sends, whether or not a plan is held; the host refuses a missing required box.
    [Fact]
    public void TheFields_RequireNoMember()
    {
        Assert.DoesNotContain(typeof(FlightplanFields).GetProperties(), p => p.IsDefined(typeof(RequiredMemberAttribute)));
    }

    [Fact]
    public void Send_IsTheOnlyFlightplanWrite_ThatTakesTheFields()
    {
        string[] writes = typeof(IFlightplanApi).GetMethods()
            .Where(m => m.GetParameters().Any(p => p.ParameterType == typeof(FlightplanFields)))
            .Select(m => m.Name).ToArray();

        Assert.Equal(["Send"], writes);
        Assert.Null(typeof(IFlightplanApi).GetMethod("Amend"));
        Assert.Null(typeof(IFlightplanApi).GetMethod("File"));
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
