namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a use: another pane drawn inside this part, with that pane's own contract, scopes and actions.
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

    private protected override UseBuilder NewStateBlock() => new();
}
