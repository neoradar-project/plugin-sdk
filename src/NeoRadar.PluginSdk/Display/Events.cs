namespace NeoRadar.PluginSdk.Display;

/// <summary>
/// Raised after the active profile's display settings may have changed, a profile switch included; read them again.
/// </summary>
/// <param name="ProfileName">The active profile's name, or null when none is open.</param>
public sealed record DisplaySettingsChangedEvent(string? ProfileName);

/// <summary>
/// Raised after a profile was opened, closed or moved among the main radar window's tabs.
/// </summary>
/// <param name="Count">The number of open profiles.</param>
public sealed record OpenProfilesChangedEvent(int Count);
