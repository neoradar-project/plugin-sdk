using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a named place a component's caller fills, so a finished tree holds no slot.
/// </summary>
/// <remarks>A component is a method that takes an optional part for each slot; this puts that part, or the default, in place.</remarks>
public sealed class SlotBuilder(string? name = null)
{
    /// <summary>
    /// Gets the slot's name.
    /// </summary>
    public string Name { get; } = name ?? "content";

    /// <summary>
    /// Returns the part that fills the slot: the one given, else the default content, else none.
    /// </summary>
    public PartBuilder? Fill(PartBuilder? given, PartBuilder? defaultContent = null) => given ?? defaultContent;
}
