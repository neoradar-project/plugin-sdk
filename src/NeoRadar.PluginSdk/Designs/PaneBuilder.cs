using System;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a pane: its frame, its root part, and the tokens, styles, patterns and images its parts name.
/// </summary>
/// <remarks>
/// The builder records each call and the host replays them into the client's own builders, which refuse a value out of
/// range with a finding in the plugin's log. Every frame value is fixed, and one left unset takes the contract's default.
/// </remarks>
public sealed class PaneBuilder
{
    /// <summary>
    /// Creates a builder for the pane a reference names.
    /// </summary>
    /// <param name="contract">The contract a second pane is over, or null for the reference's own.</param>
    public PaneBuilder(PaneReference reference, string? contract = null)
    {
        Reference = reference;
        Contract = contract ?? reference.Contract;
    }

    /// <summary>
    /// Gets the pane this builder stands for.
    /// </summary>
    public PaneReference Reference { get; }

    /// <summary>
    /// Gets the name of the contract the pane is over.
    /// </summary>
    public string Contract { get; }

    internal PaneRecording Record() => throw new NotImplementedException();
}
