namespace NeoRadar.PluginSdk.Actions;

/// <summary>
/// Raised after a toggle action's state may have changed; read it again with <see cref="IActionApi.IsOn"/>.
/// </summary>
/// <param name="Name">The toggle's name; for one that takes an argument, any of its arguments may have changed.</param>
public sealed record ActionStateChangedEvent(string Name);
