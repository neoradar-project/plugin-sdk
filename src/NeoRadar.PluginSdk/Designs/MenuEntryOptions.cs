namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents when a menu's entry is listed and what is done once it has run.
/// </summary>
public sealed record MenuEntryOptions
{
    /// <summary>
    /// Gets the condition the entry, or each row of a generated entry, is listed while it holds; null always lists it.
    /// </summary>
    /// <remarks>It can only leave an entry out: an action the client does not offer never runs.</remarks>
    public Condition? When { get; init; }

    /// <summary>
    /// Gets what is done while the entry's action is not offered; null hides it in an action menu and greys it in any other.
    /// </summary>
    public UnavailableRow? Unavailable { get; init; }

    /// <summary>
    /// Gets the text at the entry's end, or a whole <c>&amp;key</c>, read by a look as <c>entryDetail</c>; null takes the action's own.
    /// </summary>
    /// <remarks>On a flight, <c>&amp;futureOwnerID</c> is the position identifier of the controller the flight is offered to.</remarks>
    public string? Detail { get; init; }

    /// <summary>
    /// Gets whether the menu stays open after the entry runs, its entries read again.
    /// </summary>
    public bool KeepOpen { get; init; }

    /// <summary>
    /// Gets the note a generated entry lists when it makes no row; null lists nothing, and any other entry ignores it.
    /// </summary>
    public string? WhenEmpty { get; init; }
}
