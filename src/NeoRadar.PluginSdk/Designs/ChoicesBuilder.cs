using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a pane's choices, each a name and its words, the first word its start value.
/// </summary>
/// <remarks>A choice is read as <c>choice:&lt;name&gt;</c> and set by <c>pane:choose:&lt;name&gt;:&lt;word&gt;</c>.</remarks>
public sealed class ChoicesBuilder
{
    internal List<KeyValuePair<string, IReadOnlyList<string>>> Recorded { get; } = [];

    /// <summary>
    /// Adds a choice of one to sixteen words, each a name and none twice, where a refused choice is not made.
    /// </summary>
    public ChoicesBuilder Choice(string name, params string[] words)
    {
        Recorded.Add(new(name, [.. words]));
        return this;
    }
}
