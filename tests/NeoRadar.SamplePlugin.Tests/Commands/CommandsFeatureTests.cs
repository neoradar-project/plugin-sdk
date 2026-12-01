using System.Linq;
using NeoRadar.PluginSdk.Chat;
using NeoRadar.SamplePlugin.Commands;
using NeoRadar.SamplePlugin.Common.Events;
using NeoRadar.SamplePlugin.Tests.Fakes;
using Xunit;

namespace NeoRadar.SamplePlugin.Tests.Commands;

public sealed class CommandsFeatureTests
{
    private readonly FakeCoreApi _core = new();

    public CommandsFeatureTests()
        => new CommandsFeature(_core.ChatFake, _core.AircraftFake, _core.LoggerFake, new PluginEventBus(_core.LoggerFake)).Initialize();

    [Fact]
    public void TheSwitch_DeclaresOnAndOff_AndAnswersWithTheValueTheHostPassed()
    {
        CommandParameter state = _core.ChatFake.Commands.Values.Single(c => c.Name == "sampleSwitch").Definition.Parameters.Single();

        Assert.Equal(["on", "off"], state.AllowedValues!);
        Assert.Equal("Sample switch is on (received 'on')", _core.ChatFake.Run("sampleSwitch", "on").Message);
    }

    [Fact]
    public void TheChatProbes_AreRegisteredAsOneGroup_AndEachRunsUnderItsFullName()
    {
        Assert.Equal("Sent the SYSTEM probe", _core.ChatFake.Run("sampleChat system").Message);
        Assert.Equal("Sent the channel probe", _core.ChatFake.Run("sampleChat channel").Message);
    }

    [Fact]
    public void TheTestCommand_RunsAsSampleTest_AndShowsTheArgumentsItReceived()
    {
        Assert.Equal("Test ran with no arguments", _core.ChatFake.Run("sample test").Message);
        Assert.Equal("Test ran with: EGLL, 27L", _core.ChatFake.Run("sample test", "EGLL", "27L").Message);
    }

    [Fact]
    public void TheCallsignCommand_DeclaresAPattern()
    {
        CommandParameter callsign = _core.ChatFake.Commands.Values.Single(c => c.Name == "sampleCallsign").Definition.Parameters.Single();

        Assert.Equal(CallsignPatternCommand.CallsignPattern, callsign.Pattern);
    }
}
