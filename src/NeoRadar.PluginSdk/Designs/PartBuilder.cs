using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a part of any block, as a parent or a slot takes it.
/// </summary>
/// <remarks>The builder only records; the client builds the part and tells each refused value in the plugin's log.</remarks>
public abstract class PartBuilder
{
    private protected PartBuilder(string block, string? id, bool isStateBlock)
    {
        Id = id;
        IsStateBlock = isStateBlock;
        Recorded = new RecordedPart(block, id);
    }

    /// <summary>
    /// Gets the part's id, or null for a part with none.
    /// </summary>
    public string? Id { get; }

    internal RecordedPart Recorded { get; }

    private protected bool IsStateBlock { get; }
}
