namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a use: another pane drawn inside this part, or a component of the pane's contract that the client draws.
/// </summary>
public sealed class UseBuilder : PartBuilder<UseBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public UseBuilder(string? id = null)
        : base("use", id)
    {
    }

    private UseBuilder()
        : base("use", null)
    {
    }

    /// <summary>
    /// Sets the pane drawn inside the part.
    /// </summary>
    public UseBuilder Pane(PaneReference pane)
    {
        Recorded.Fixed.Add(new("pane", pane));
        return this;
    }

    /// <summary>
    /// Sets the component of the pane's contract that the client draws in the part, such as a bar's <c>windowCaption</c>.
    /// </summary>
    public UseBuilder Component(string name)
    {
        Recorded.Fixed.Add(new("component", name));
        return this;
    }

    /// <summary>
    /// Sets the part the design draws in one slot of the component, in place of the client's own.
    /// </summary>
    public UseBuilder Slot(string name, PartBuilder part)
    {
        Recorded.SlotParts.Add(new(name, part.Recorded));
        return this;
    }

    private protected override UseBuilder NewStateBlock() => new();
}
