namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a pane by its contract and, for a contract with one pane per name, the instance's name.
/// </summary>
/// <param name="Contract">The contract's name, such as <c>selectionDetail</c> or <c>list</c>.</param>
/// <param name="Instance">The instance's name, or null for a contract with one pane.</param>
public readonly record struct PaneReference(string Contract, string? Instance = null)
{
    /// <summary>
    /// Returns the reference as a design writes it, <c>contract</c> or <c>contract:instance</c>.
    /// </summary>
    public override string ToString() => Instance is null ? Contract : $"{Contract}:{Instance}";
}
