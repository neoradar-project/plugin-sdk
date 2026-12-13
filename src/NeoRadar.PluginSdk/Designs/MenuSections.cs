namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Provides the names of the sections the client makes, which a menu's generated entry lists one row at a time.
/// </summary>
/// <remarks>A row's value is what <c>entryValue</c> reads; a condition on the entry reads the row's own keys as well.</remarks>
public static class MenuSections
{
    /// <summary>
    /// Gets the section of the package's lists, each row's value the list's name, running <c>toggleList</c> for it.
    /// </summary>
    public const string Lists = "lists";

    /// <summary>
    /// Gets the section of the inset radar windows, each row showing or hiding one.
    /// </summary>
    public const string Insets = "insets";

    /// <summary>
    /// Gets the section of the plugins' windows and listed screens, each row opening or closing one.
    /// </summary>
    public const string PluginWindows = "pluginWindows";

    /// <summary>
    /// Gets the section of the plugins' own menu items, each row running one.
    /// </summary>
    public const string PluginEntries = "pluginEntries";

    /// <summary>
    /// Gets the section of the open profiles, in tab order, each row's value the profile's id, making it active.
    /// </summary>
    /// <remarks>A row reads <c>tabName</c>, <c>tabIsActive</c>, <c>tabIsMain</c>, <c>profileId</c> and <c>profileFolder</c>, the
    /// profile's folders joined by <c>/</c>, empty at the package's root.</remarks>
    public const string Profiles = "profiles";

    /// <summary>
    /// Gets the section of every profile of the package, in the profile picker's order, each row's value the profile's id,
    /// opening it or making it active.
    /// </summary>
    /// <remarks>A row reads <c>profileId</c>, <c>profileName</c>, <c>profileFolder</c>, <c>profileIsOpen</c>, <c>profileIsActive</c>,
    /// <c>profileIsMain</c> and <c>profileIsRelated</c>, each flag <c>1</c> or <c>0</c>. A related profile is one the main profile
    /// opens with it, which is every open profile but the main.</remarks>
    public const string PackageProfiles = "packageProfiles";

    /// <summary>
    /// Gets the section of the chat's channels: All first, then the channels in the chat window's tab order, each row's value
    /// the channel's id, running <c>selectChatChannel</c> for it.
    /// </summary>
    /// <remarks>A row reads <c>chatChannelName</c>, <c>chatChannelKind</c>, <c>chatChannelUnreadCount</c>, <c>chatChannelIsUnread</c>
    /// and <c>chatChannelIsSelected</c>, each flag <c>1</c> or <c>0</c>. All's id is <c>*ALL</c>, its kind <c>all</c>, and its
    /// unread count that of every channel.</remarks>
    public const string ChatChannels = "chatChannels";

    /// <summary>
    /// Gets the section of the label item groups of the system shown on the view the menu acts on, each row's value the group's
    /// name, showing or hiding it.
    /// </summary>
    public const string TagItemGroups = "tagItemGroups";
}
