using NeoRadar.PluginSdk.Coordination;

namespace NeoRadar.SamplePlugin.Tests.Fakes;

internal sealed class FakeCoordinationApi : ICoordinationApi
{
    public CoordinationSummary? GetSummary(string callsign) => null;
}
