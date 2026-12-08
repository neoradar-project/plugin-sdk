using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a menu a part of the pane opens by naming <c>menu:&lt;name&gt;</c> in an event, drawn by the theme's menu pane.
/// </summary>
/// <remarks>
/// A menu goes into the theme's set with the replacement that carries it, so any pane of the theme may open it; a second
/// menu of the same name in the set is refused with a finding. The theme draws it with a replacement of the pane
/// <c>menu:&lt;name&gt;</c>, else of <c>menu</c>; with neither, the menu does not open. A condition reads the entry's row
/// keys, then the session's, then the keys of the pane that opened the menu.
/// </remarks>
public sealed class MenuBuilder
{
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
    /// opens that menu as a submenu, as <see cref="Submenu"/> does, and its conditions are not read.</param>
    /// <param name="label">The text shown, or a whole <c>&amp;key</c>; null shows the action's title.</param>
    /// <param name="icon">The icon, as <c>icon:&lt;name&gt;</c> or a whole <c>&amp;key</c>; null shows the action's.</param>
    /// <param name="isOn">When the entry reads as on; null takes the action's own on state.</param>
    /// <param name="isEnabled">When the entry may run, beside the action being available; null leaves it to the action.</param>
    public MenuBuilder Action(string reference, string? label = null, string? icon = null, Condition? isOn = null, Condition? isEnabled = null)
    {
        Entries.Add(new RecordedMenuEntry.Action(reference, label, icon, isOn, isEnabled));
        return this;
    }

    /// <summary>
    /// Adds a line between entries.
    /// </summary>
    public MenuBuilder Separator()
    {
        Entries.Add(new RecordedMenuEntry.Separator());
        return this;
    }

    /// <summary>
    /// Adds a heading that runs nothing.
    /// </summary>
    /// <param name="label">The text shown, or a whole <c>&amp;key</c>.</param>
    public MenuBuilder Header(string label)
    {
        Entries.Add(new RecordedMenuEntry.Header(label));
        return this;
    }

    /// <summary>
    /// Adds an entry that opens another menu of the theme beside this one.
    /// </summary>
    /// <param name="label">The text shown; null shows the menu's name.</param>
    public MenuBuilder Submenu(string menu, string? label = null)
    {
        Entries.Add(new RecordedMenuEntry.Submenu(menu, label));
        return this;
    }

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
    public MenuBuilder Generated(
        string section, string? reference = null, Condition? when = null, Condition? isOn = null, Condition? isEnabled = null, string? label = null)
    {
        Entries.Add(new RecordedMenuEntry.Generated(section, reference, when, isOn, isEnabled, label, null, null));
        return this;
    }

    /// <summary>
    /// Adds the rows of a section as <see cref="Generated"/> does, each put in a submenu titled with its value of a row key.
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
    public MenuBuilder GeneratedInGroups(
        string section,
        string groupBy,
        string? groupSeparator = null,
        string? reference = null,
        Condition? when = null,
        Condition? isOn = null,
        Condition? isEnabled = null,
        string? label = null)
    {
        Entries.Add(new RecordedMenuEntry.Generated(section, reference, when, isOn, isEnabled, label, groupBy, groupSeparator));
        return this;
    }

    /// <summary>
    /// Adds an entry for one value, which runs an action with the value as its row's <c>entryValue</c>.
    /// </summary>
    /// <param name="reference">The action, such as <c>setRange:&amp;entryValue</c>.</param>
    /// <param name="label">The text shown; null shows the value.</param>
    /// <param name="isOn">When the entry reads as on; null takes the action's own on state.</param>
    /// <param name="isEnabled">When the entry may run, beside the action being available; null leaves it to the action.</param>
    public MenuBuilder Value(string value, string reference, string? label = null, Condition? isOn = null, Condition? isEnabled = null)
    {
        Entries.Add(new RecordedMenuEntry.Value(value, reference, label, isOn, isEnabled));
        return this;
    }
}

// One entry as its builder call left it; the client checks every name and condition.
internal abstract record RecordedMenuEntry
{
    private RecordedMenuEntry() { }

    public sealed record Action(string Reference, string? Label, string? Icon, Condition? IsOn, Condition? IsEnabled) : RecordedMenuEntry;

    public sealed record Separator : RecordedMenuEntry;

    public sealed record Header(string Label) : RecordedMenuEntry;

    public sealed record Submenu(string Menu, string? Label) : RecordedMenuEntry;

    public sealed record Generated(
        string Section, string? Reference, Condition? When, Condition? IsOn, Condition? IsEnabled, string? Label, string? GroupBy, string? GroupSeparator)
        : RecordedMenuEntry;

    public sealed record Value(string Written, string Reference, string? Label, Condition? IsOn, Condition? IsEnabled) : RecordedMenuEntry;
}
