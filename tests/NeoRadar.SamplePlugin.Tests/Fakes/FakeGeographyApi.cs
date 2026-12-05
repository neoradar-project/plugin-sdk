using System;
using System.Collections.Generic;
using NeoRadar.PluginSdk.Flightplan;
using NeoRadar.PluginSdk.Geography;

namespace NeoRadar.SamplePlugin.Tests.Fakes;

internal sealed class FakeGeographyApi : IGeographyApi
{
    public IReadOnlyList<SectorInfo> GetSectors() => Array.Empty<SectorInfo>();

    public IReadOnlyList<PositionInfo> GetPositions() => Array.Empty<PositionInfo>();

    public Position? FindFix(string identifier, double? nearLatitude = null, double? nearLongitude = null) => null;
}
