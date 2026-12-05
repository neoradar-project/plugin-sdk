using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a pane contract a plugin registers, whose keys and source rows the plugin fills and its built panes read.
/// </summary>
/// <param name="Name">The short name: a letter, then letters, digits, '_' or '-', 64 at most, never '.' or ':'; the host prefixes the plugin's name and a dot.</param>
/// <param name="Keys">The keys a pane over the contract reads, each in the pane's scope or a source's rows.</param>
/// <param name="Sources">The names of the sources a <c>repeat</c> in the pane draws a part for each row of.</param>
public sealed record PaneContractDefinition(
    string Name,
    IReadOnlyList<PaneContractKey> Keys,
    IReadOnlyList<string> Sources);

/// <summary>
/// Represents one key of a contract a plugin registers.
/// </summary>
/// <param name="Name">A letter, then letters, digits, '_' or '-', 64 at most.</param>
/// <param name="Source">The source whose rows hold the key, or null for a key read anywhere in the pane.</param>
public sealed record PaneContractKey(string Name, string? Source = null);
