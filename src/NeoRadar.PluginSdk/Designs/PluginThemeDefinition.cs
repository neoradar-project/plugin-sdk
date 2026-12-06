using System.Collections.Generic;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a theme a plugin offers with the client's colour themes, whose replacements stand in for the client's panes.
/// </summary>
/// <remarks>
/// Only the active theme's replacements apply, and a controller, a pin or a system's <c>theme:</c> chooses it. While the way
/// back is on, the client passes over every plugin theme to the next theme that is not one.
/// </remarks>
/// <param name="Name">A letter, then letters, digits, '_' or '-', 64 at most, which forms the theme's id.</param>
/// <param name="Colours">The theme's colours by token name, spelt as the client's themes spell them, dots included.</param>
public sealed record PluginThemeDefinition(string Name, IReadOnlyDictionary<string, RgbaColor> Colours);
