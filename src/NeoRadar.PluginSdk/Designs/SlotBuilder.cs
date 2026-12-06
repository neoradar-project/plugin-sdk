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
    /// Returns the part that fills the slot: the one given, else the default content, else an empty fill the client draws nothing for.
    /// </summary>
    /// <remarks>An empty fill still carries the slot's name, so the client checks the name as it does any slot's.</remarks>
    public PartBuilder? Fill(PartBuilder? given, PartBuilder? defaultContent = null)
    {
        PartBuilder? fills = given ?? defaultContent;
        if (fills is null) return new Unfilled(Name);

        fills.Recorded.Slots.Add(Name);
        return fills;
    }

    private sealed class Unfilled(string slot) : PartBuilder(new RecordedPart("slot", slot), null);
}
