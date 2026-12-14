using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a menu, opened by a part that names <c>menu:&lt;name&gt;</c> in an event or in place of the client's action menu of its name.
/// </summary>
/// <remarks>
/// <para>
/// A menu goes into the theme's set with the replacement that carries it (<see cref="PaneBuilder.Menus"/>) or on its own
/// (<see cref="IDesignsApi.SubmitMenu"/>), so any pane of the theme may open it. <see cref="IDesignsApi.SubmitMenu"/> replaces
/// the menu it was given before under the same name. A name two panes carry is kept from one of them, with a finding, and a menu
/// submitted on its own is kept over one a pane carries. The theme draws it with a replacement of the pane
/// <c>menu:&lt;name&gt;</c>, else of <c>menu</c>; with neither, a submenu of an action menu is drawn as the menu it is opened
/// from, and any other menu does not open. A condition reads the entry's row keys, then the session's, then the keys of the pane
/// that opened the menu.
/// </para>
/// <para>
/// The client's action menus are <c>callsignMenu</c>, <c>groundStatusMenu</c>, <c>voiceTypeMenu</c> and <c>tagTogglesMenu</c>,
/// opened on a clicked flight, and <c>mapContextMenu</c>, opened on a radar view. A menu of one of these names takes the
/// place of the client's whole while the theme is active, and is drawn by the client's own look where the theme has none. Its
/// entries run the click actions a label binds, on the flight clicked, as well as catalogue actions, and its conditions read
/// that flight's keys first. An entry whose action is one of the client's click actions needs a label, as such an action has
/// no title; a plugin's own tag action shows its <see cref="Tag.TagActionDefinition.Title"/>. A menu with no entry the flight
/// could click gives way to the client's own.
/// </para>
/// <para>
/// A look reads an action menu's title as <c>menuTitle</c>, why the last entry run was refused as <c>menuRefusal</c>, and an
/// entry's text at its end as <c>entryDetail</c>.
/// </para>
/// </remarks>
public sealed class MenuBuilder
{
    // On each overload without options, so a null written after the required arguments is still read as its next text.
    private const int WithoutOptions = 1;

    private static readonly MenuEntryOptions s_noOptions = new();

    /// <summary>
    /// Creates a builder for the menu of a name.
    /// </summary>
    /// <param name="name">The name <c>menu:&lt;name&gt;</c> opens; never <c>run</c>, <c>close</c>, <c>openSubmenu</c> or <c>retry</c>.</param>
    public MenuBuilder(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Gets the name the menu is opened by.
    /// </summary>
    public string Name { get; }

    internal List<RecordedMenuEntry> Entries { get; } = [];

    internal Length? RecordedMinWidth { get; private set; }

    /// <summary>
    /// Sets the least width the menu is drawn at, in place of the one its look's root gives.
    /// </summary>
    /// <param name="width">The width, such as <c>96</c> DIP; the menu still widens to fit its longest entry.</param>
    public MenuBuilder MinWidth(Length width)
    {
        RecordedMinWidth = width;
        return this;
    }

    /// <summary>
    /// Adds an entry that runs a catalogue action, a <c>pane:</c> action of the pane that opened the menu, or opens another menu.
    /// </summary>
    /// <param name="reference">The action as a part's event names it, such as <c>toggleActiveAirports</c>; <c>menu:&lt;name&gt;</c>
    /// opens that menu as a submenu, and the entry's on and enabled conditions are not read.</param>
    /// <param name="label">The text shown, or a whole <c>&amp;key</c>; null shows the action's title.</param>
    /// <param name="icon">The icon, as <c>icon:&lt;name&gt;</c> or a whole <c>&amp;key</c>; null shows the action's.</param>
    /// <param name="isOn">When the entry reads as on; null takes the action's own on state.</param>
    /// <param name="isEnabled">When the entry may run, beside the action being available; null leaves it to the action.</param>
    [OverloadResolutionPriority(WithoutOptions)]
    public MenuBuilder Action(string reference, string? label = null, string? icon = null, Condition? isOn = null, Condition? isEnabled = null)
        => Action(reference, s_noOptions, label, icon, isOn, isEnabled);

    /// <summary>
    /// Adds an entry that runs an action, with when it is listed and what is done once it has run.
    /// </summary>
    /// <param name="reference">The action, as the other overload takes it.</param>
    /// <param name="options">When the entry is listed, what is done while its action is not offered, the text at its end and
    /// whether the menu stays open.
    /// Null is no options. Options made in the call name their type, <c>new MenuEntryOptions { ... }</c>, or the argument,
    /// <c>options: new() { ... }</c>: a bare <c>new() { ... }</c> is taken for the label and does not compile.</param>
    /// <param name="label">The text shown, or a whole <c>&amp;key</c>; null shows the action's title.</param>
    /// <param name="icon">The icon, as <c>icon:&lt;name&gt;</c> or a whole <c>&amp;key</c>; null shows the action's.</param>
    /// <param name="isOn">When the entry reads as on; null takes the action's own on state.</param>
    /// <param name="isEnabled">When the entry may run, beside the action being available; null leaves it to the action.</param>
    public MenuBuilder Action(
        string reference, MenuEntryOptions options, string? label = null, string? icon = null, Condition? isOn = null, Condition? isEnabled = null)
        => Add(new RecordedMenuEntry.Action(reference, label, icon, isOn, isEnabled, options ?? s_noOptions));

    /// <summary>
    /// Adds a line between entries.
    /// </summary>
    public MenuBuilder Separator() => Add(new RecordedMenuEntry.Separator());

    /// <summary>
    /// Adds a heading that runs nothing.
    /// </summary>
    /// <param name="label">The text shown, or a whole <c>&amp;key</c>.</param>
    public MenuBuilder Header(string label) => Add(new RecordedMenuEntry.Header(label));

    /// <summary>
    /// Adds text a controller cannot click.
    /// </summary>
    /// <param name="label">The text shown, or a whole <c>&amp;key</c>.</param>
    /// <param name="when">Lists the note only while it holds; null always lists it.</param>
    public MenuBuilder Note(string label, Condition? when = null) => Add(new RecordedMenuEntry.Note(label, when));

    /// <summary>
    /// Adds an entry that opens another menu of the theme beside this one.
    /// </summary>
    /// <remarks>An action menu lists it only while the other menu has an entry to click, a greyed one included.</remarks>
    /// <param name="label">The text shown; null shows the menu's name.</param>
    public MenuBuilder Submenu(string menu, string? label = null) => Submenu(menu, label, null);

    /// <summary>
    /// Adds an entry that opens another menu of the theme beside this one, listed only while a condition holds.
    /// </summary>
    /// <remarks>An action menu lists it only while the other menu also has an entry to click, a greyed one included.</remarks>
    /// <param name="label">The text shown; null shows the menu's name.</param>
    /// <param name="when">Lists the entry only while it holds; null adds no condition.</param>
    public MenuBuilder Submenu(string menu, string? label, Condition? when) => Add(new RecordedMenuEntry.Submenu(menu, label, when));

    /// <summary>
    /// Adds one entry for each row of a section the client makes, named in <see cref="MenuSections"/>, or of a value set the
    /// pane that opened the menu offers.
    /// </summary>
    /// <param name="reference">The action each row runs, read in the row's scope, such as <c>switchProfile:&amp;profileId</c>;
    /// null runs the row's own.</param>
    /// <param name="when">Which rows are listed, read over each row's keys; null lists every row.</param>
    /// <param name="isOn">When a row reads as on; null takes the row's own on state.</param>
    /// <param name="isEnabled">When a row may run, beside its action being available; null leaves it to the action.</param>
    /// <param name="label">The text each row shows, or a whole <c>&amp;key</c> read over the row, such as <c>&amp;profileId</c>;
    /// null shows the row's own.</param>
    [OverloadResolutionPriority(WithoutOptions)]
    public MenuBuilder Generated(
        string section, string? reference = null, Condition? when = null, Condition? isOn = null, Condition? isEnabled = null, string? label = null)
        => Generated(section, new MenuEntryOptions { When = when }, reference, isOn, isEnabled, label);

    /// <summary>
    /// Adds one entry for each row of a section or value set, with which rows are listed and what is done once one has run.
    /// </summary>
    /// <param name="section">A section the client makes, named in <see cref="MenuSections"/>, or a value set of the opening pane.</param>
    /// <param name="options">Which rows are listed, what is done with one whose action is not offered, the text at its end,
    /// whether the menu stays open, and the note shown for no row.
    /// Null is no options. Options made in the call name their type, <c>new MenuEntryOptions { ... }</c>, or the argument,
    /// <c>options: new() { ... }</c>: a bare <c>new() { ... }</c> is taken for the action and does not compile.</param>
    /// <param name="reference">The action each row runs, read in the row's scope; null runs the row's own.</param>
    /// <param name="isOn">When a row reads as on; null takes the row's own on state.</param>
    /// <param name="isEnabled">When a row may run, beside its action being available; null leaves it to the action.</param>
    /// <param name="label">The text each row shows, or a whole <c>&amp;key</c> read over the row; null shows the row's own.</param>
    public MenuBuilder Generated(
        string section, MenuEntryOptions options, string? reference = null, Condition? isOn = null, Condition? isEnabled = null, string? label = null)
        => Add(new RecordedMenuEntry.Generated(section, reference, isOn, isEnabled, label, null, null, options ?? s_noOptions));

    /// <summary>
    /// Adds the rows of a section as <see cref="Generated(string, string?, Condition?, Condition?, Condition?, string?)"/> does, each put in a submenu titled with its value of a row key.
    /// </summary>
    /// <remarks>
    /// A row whose value is empty lists in this menu, before the submenus. Each submenu lists its own rows first, then a submenu
    /// for each group one level in, in the order of the group's first row. The client makes the submenus, drawn by this menu's
    /// look, and they count against no menu limit.
    /// </remarks>
    /// <param name="section">A section the client makes, named in <see cref="MenuSections"/>, or a value set of the opening pane.</param>
    /// <param name="groupBy">The row key whose value names each row's submenu, such as <c>profileFolder</c>.</param>
    /// <param name="groupSeparator">Splits the value into nested submenus, such as <c>/</c> for a folder path; null keeps one level.</param>
    /// <param name="reference">The action each row runs, read in the row's scope; null runs the row's own.</param>
    /// <param name="when">Which rows are listed, read over each row's keys; null lists every row.</param>
    /// <param name="isOn">When a row reads as on; null takes the row's own on state.</param>
    /// <param name="isEnabled">When a row may run, beside its action being available; null leaves it to the action.</param>
    /// <param name="label">The text each row shows, or a whole <c>&amp;key</c> read over the row; null shows the row's own.</param>
    [OverloadResolutionPriority(WithoutOptions)]
    public MenuBuilder GeneratedInGroups(
        string section,
        string groupBy,
        string? groupSeparator = null,
        string? reference = null,
        Condition? when = null,
        Condition? isOn = null,
        Condition? isEnabled = null,
        string? label = null)
        => GeneratedInGroups(section, groupBy, new MenuEntryOptions { When = when }, groupSeparator, reference, isOn, isEnabled, label);

    /// <summary>
    /// Adds the rows of a section in submenus by a row key, with which rows are listed and what is done once one has run.
    /// </summary>
    /// <param name="section">A section the client makes, named in <see cref="MenuSections"/>, or a value set of the opening pane.</param>
    /// <param name="groupBy">The row key whose value names each row's submenu, such as <c>profileFolder</c>.</param>
    /// <param name="options">Which rows are listed, what is done with one whose action is not offered, the text at its end,
    /// whether the menu stays open, and the note shown for no row.
    /// Null is no options. Options made in the call name their type, <c>new MenuEntryOptions { ... }</c>, or the argument,
    /// <c>options: new() { ... }</c>: a bare <c>new() { ... }</c> is taken for the group separator and does not compile.</param>
    /// <param name="groupSeparator">Splits the value into nested submenus, such as <c>/</c> for a folder path; null keeps one level.</param>
    /// <param name="reference">The action each row runs, read in the row's scope; null runs the row's own.</param>
    /// <param name="isOn">When a row reads as on; null takes the row's own on state.</param>
    /// <param name="isEnabled">When a row may run, beside its action being available; null leaves it to the action.</param>
    /// <param name="label">The text each row shows, or a whole <c>&amp;key</c> read over the row; null shows the row's own.</param>
    public MenuBuilder GeneratedInGroups(
        string section,
        string groupBy,
        MenuEntryOptions options,
        string? groupSeparator = null,
        string? reference = null,
        Condition? isOn = null,
        Condition? isEnabled = null,
        string? label = null)
        => Add(new RecordedMenuEntry.Generated(section, reference, isOn, isEnabled, label, groupBy, groupSeparator, options ?? s_noOptions));

    /// <summary>
    /// Adds an entry for one value, which runs an action with the value as its row's <c>entryValue</c>.
    /// </summary>
    /// <param name="reference">The action, such as <c>setRange:&amp;entryValue</c>.</param>
    /// <param name="label">The text shown; null shows the value.</param>
    /// <param name="isOn">When the entry reads as on; null takes the action's own on state.</param>
    /// <param name="isEnabled">When the entry may run, beside the action being available; null leaves it to the action.</param>
    [OverloadResolutionPriority(WithoutOptions)]
    public MenuBuilder Value(string value, string reference, string? label = null, Condition? isOn = null, Condition? isEnabled = null)
        => Value(value, reference, s_noOptions, label, isOn, isEnabled);

    /// <summary>
    /// Adds an entry for one value, with when it is listed and what is done once it has run.
    /// </summary>
    /// <param name="reference">The action, such as <c>setRange:&amp;entryValue</c>.</param>
    /// <param name="options">When the entry is listed, what is done while its action is not offered, the text at its end and
    /// whether the menu stays open.
    /// Null is no options. Options made in the call name their type, <c>new MenuEntryOptions { ... }</c>, or the argument,
    /// <c>options: new() { ... }</c>: a bare <c>new() { ... }</c> is taken for the label and does not compile.</param>
    /// <param name="label">The text shown; null shows the value.</param>
    /// <param name="isOn">When the entry reads as on; null takes the action's own on state.</param>
    /// <param name="isEnabled">When the entry may run, beside the action being available; null leaves it to the action.</param>
    public MenuBuilder Value(
        string value, string reference, MenuEntryOptions options, string? label = null, Condition? isOn = null, Condition? isEnabled = null)
        => Add(new RecordedMenuEntry.Value(value, reference, label, isOn, isEnabled, options ?? s_noOptions));

    // The menu alone, as the client's reader takes one no pane carries.
    internal byte[] Record() => WritePaneSubmission.WriteMenu(this);

    private MenuBuilder Add(RecordedMenuEntry entry)
    {
        Entries.Add(entry);
        return this;
    }
}

// One entry as its builder call left it; the client checks every name and condition.
internal abstract record RecordedMenuEntry
{
    private RecordedMenuEntry() { }

    public sealed record Action(string Reference, string? Label, string? Icon, Condition? IsOn, Condition? IsEnabled, MenuEntryOptions Options)
        : RecordedMenuEntry;

    public sealed record Separator : RecordedMenuEntry;

    public sealed record Header(string Label) : RecordedMenuEntry;

    public sealed record Note(string Label, Condition? When) : RecordedMenuEntry;

    public sealed record Submenu(string Menu, string? Label, Condition? When) : RecordedMenuEntry;

    public sealed record Generated(
        string Section, string? Reference, Condition? IsOn, Condition? IsEnabled, string? Label, string? GroupBy, string? GroupSeparator, MenuEntryOptions Options)
        : RecordedMenuEntry;

    public sealed record Value(string Written, string Reference, string? Label, Condition? IsOn, Condition? IsEnabled, MenuEntryOptions Options)
        : RecordedMenuEntry;
}
