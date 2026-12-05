using NeoRadar.PluginSdk.Weather;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>METAR events, on client threads.</summary>
internal interface IWeatherEventHandler
{
    void OnMetarUpdated(MetarUpdatedEvent evt) { }
}
