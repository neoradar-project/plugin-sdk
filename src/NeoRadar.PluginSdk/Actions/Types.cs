using System;
using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Actions;

/// <summary>
/// Represents one action the client offers.
/// </summary>
public sealed record ClientAction
{
    /// <summary>
    /// Gets the name a reference uses, such as <c>toggleFilter</c>.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the short title the hotkey settings show.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the one-line description the hotkey settings show.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Gets whether the action is a toggle with an on/off state <see cref="IActionApi.IsOn"/> reads.
    /// </summary>
    public bool IsToggle { get; init; }

    /// <summary>
    /// Gets the arguments the action takes as it stands now, or an empty list when it takes none.
    /// </summary>
    public IReadOnlyList<string> Arguments { get; init; } = Array.Empty<string>();
}
