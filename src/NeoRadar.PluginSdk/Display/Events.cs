namespace NeoRadar.PluginSdk.Display;

/// <summary>
/// Raised after the active profile's display settings may have changed, a profile switch included; read them again.
/// </summary>
/// <param name="ProfileName">The active profile's name, or null when none is open.</param>
public sealed record DisplaySettingsChangedEvent(string? ProfileName);
