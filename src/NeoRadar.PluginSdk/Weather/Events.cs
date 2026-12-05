namespace NeoRadar.PluginSdk.Weather;

/// <summary>
/// Represents the client receiving a new METAR for an airport.
/// </summary>
/// <param name="Icao">The airport's ICAO code.</param>
public sealed record MetarUpdatedEvent(string Icao);
