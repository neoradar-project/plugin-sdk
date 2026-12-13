using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Provides the client's design blocks: themes whose built panes replace the client's, and panes over the plugin's own contracts.
/// </summary>
/// <remarks>
/// Everything the plugin registers is removed when it unloads, and the client's own panes return. A refusal of a built
/// pane's value is a finding in the plugin's log, never an exception.
/// </remarks>
public interface IDesignsApi
{
    /// <summary>
    /// Registers a theme with its colours, normally once in <c>Initialize</c>.
    /// </summary>
    /// <returns>The id <c>plugin:{Manifest.Name}:THEME_{Name}</c>, or an empty string if the name is not a name or is already registered.</returns>
    string RegisterTheme(PluginThemeDefinition theme);

    /// <summary>
    /// Sets the built pane that replaces a client pane while the theme is active, replacing one submitted before for the same reference.
    /// </summary>
    /// <returns>False for a theme id the plugin did not register.</returns>
    bool SubmitReplacement(string themeId, PaneBuilder pane);

    /// <summary>
    /// Sets a menu of a theme that no pane carries, replacing one submitted before under the same name.
    /// </summary>
    /// <remarks>
    /// A menu named as one of the client's action menus, such as <c>callsignMenu</c>, is opened in its place whole while the theme
    /// is active. A menu that ends with no entries, or whose name is refused, is not set, with a finding, and the client's own
    /// opens. A menu set here is kept over one of its name a pane of the theme carries. Its look is a replacement of the pane
    /// <c>menu:&lt;name&gt;</c>, else of <c>menu</c>, submitted with <see cref="SubmitReplacement"/>; an action menu with neither
    /// wears the client's own.
    /// </remarks>
    /// <returns>False for a theme id the plugin did not register.</returns>
    bool SubmitMenu(string themeId, MenuBuilder menu);

    /// <summary>
    /// Registers a pane contract the plugin fills, normally once in <c>Initialize</c>.
    /// </summary>
    /// <remarks>Every pane reference, replacement and design names the contract by the full name this returns.</remarks>
    /// <returns>
    /// The full name <c>{Manifest.Name}.{Name}</c>, or an empty string if a name is not a name, a key names an undeclared
    /// source, or the full name is already registered.
    /// </returns>
    string RegisterContract(PaneContractDefinition contract);

    /// <summary>
    /// Sets the built pane over a contract the plugin registered, replacing one submitted before for the same reference.
    /// </summary>
    /// <returns>False for a contract the plugin did not register, named by its full name.</returns>
    bool SubmitPane(PaneBuilder pane);

    /// <summary>
    /// Sets the value of a key a contract's pane reads in the pane's scope.
    /// </summary>
    /// <remarks>Until the first value or rows are set, a pane over the contract is in its <c>loading</c> state.</remarks>
    /// <param name="contract">The contract's full name, <c>&lt;plugin&gt;.&lt;name&gt;</c>, as <see cref="RegisterContract"/> returned it.</param>
    /// <param name="value">The value as a condition compares it, where null is read as an empty string.</param>
    /// <returns>False for a contract the plugin did not register or a key it does not declare in the pane's scope.</returns>
    bool SetValue(string contract, string key, string value);

    /// <summary>
    /// Replaces the rows of a contract's source.
    /// </summary>
    /// <param name="contract">The contract's full name, <c>&lt;plugin&gt;.&lt;name&gt;</c>, as <see cref="RegisterContract"/> returned it.</param>
    /// <param name="rows">Each row's values by key, where a key the source does not declare is ignored.</param>
    /// <returns>False for a contract the plugin did not register or a source it does not declare.</returns>
    bool SetRows(string contract, string source, IReadOnlyList<IReadOnlyDictionary<string, string>> rows);

    /// <summary>
    /// Puts a contract's panes in their <c>failed</c> state until the next value or rows are set.
    /// </summary>
    /// <param name="contract">The contract's full name, <c>&lt;plugin&gt;.&lt;name&gt;</c>, as <see cref="RegisterContract"/> returned it.</param>
    /// <returns>False for a contract the plugin did not register.</returns>
    bool ReportFailed(string contract);
}
