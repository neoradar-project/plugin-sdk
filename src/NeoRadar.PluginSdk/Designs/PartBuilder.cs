namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a part of any block, as a parent or a slot takes it.
/// </summary>
/// <remarks>The builder only records; the client builds the part and tells each refused value in the plugin's log.</remarks>
public abstract class PartBuilder
{
    private protected PartBuilder(string block, string? id)
        : this(new RecordedPart(block, id), id)
    {
    }

    private protected PartBuilder(RecordedPart recorded, string? id)
    {
        Id = id;
        Recorded = recorded;
    }

    /// <summary>
    /// Gets the part's id, or null for a part with none.
    /// </summary>
    public string? Id { get; }

    internal RecordedPart Recorded { get; }
}
