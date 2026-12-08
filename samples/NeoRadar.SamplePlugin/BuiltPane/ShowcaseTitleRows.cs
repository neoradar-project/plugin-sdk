using NeoRadar.PluginSdk.Designs;

namespace NeoRadar.SamplePlugin.BuiltPane;

/// <summary>The three main-bar title rows the showcase offers as themes: a drawn caption, the client's compact caption and no caption.</summary>
internal static class ShowcaseTitleRows
{
    /// <summary>The name of the client component that draws the window's caption buttons.</summary>
    public const string WindowCaption = "windowCaption";

    /// <summary>The name of the client component holding a profile picker, a dropdown of window actions and the caption buttons.</summary>
    public const string CompactCaption = "compactCaption";

    /// <summary>The name of the source listing every profile of the package, open or not.</summary>
    public const string PackageProfiles = "packageProfiles";

    private static readonly PaneReference MainBar = new("bar", "main");

    /// <summary>A bar with profile keys, a settings key, session keys and caption buttons it draws itself.</summary>
    public static PaneBuilder Caption()
        => Frame(new PaneBuilder(MainBar))
            .Root(Row(
                ProfileKeys(),
                Key("settingsKey", "Settings", "showGeneralSettings"),
                Key("connectKey", "Connect", "toggleConnectWindow"),
                Key("disconnectKey", "Disconnect", "disconnect"),
                new TextBuilder("connection").Style("barText").Content("&connectionState"),
                new TextBuilder("clock").Style("barText").Content("&utcTimeHoursMinutes"),
                CaptionButtons()));

    /// <summary>A bar that places the client's compact caption at its trailing end.</summary>
    public static PaneBuilder Compact()
        => Frame(new PaneBuilder(MainBar))
            .Root(Row(
                new TextBuilder("clock").Style("barText").Content("&utcTimeHoursMinutes"),
                new TextBuilder("connection").Style("barText").Content("&connectionState"),
                new BoxBuilder("spacer").Width(new PartSize.Fill()),
                new UseBuilder("caption").Component(CompactCaption)));

    /// <summary>A bar with content and no caption, so the client keeps its own caption buttons in a strip above it.</summary>
    public static PaneBuilder Bare()
        => Frame(new PaneBuilder(MainBar))
            .Root(Row(
                Key("settingsKey", "Settings", "showGeneralSettings"),
                Key("connectKey", "Connect", "toggleConnectWindow"),
                new TextBuilder("clock").Style("barText").Content("&utcTimeHoursMinutes")));

    private static PaneBuilder Frame(PaneBuilder pane)
        => pane
            .Token("barFace", "#1A2228")
            .Token("keyFace", "#2A3A44")
            .Token("keyLit", "#24495A")
            .Token("keyAmber", "#8A4A3A")
            .Token("accent", "#3FD0E0")
            .Styles(
                new StyleBuilder("barText").Font("Inter").Size(11).Color("FG1"),
                new StyleBuilder("barKey")
                    .Font("Inter").Size(11).Color("FG1").Fill("keyFace")
                    .Padding(new Edges(0, 6, 0, 6))
                    .When(DesignVocabulary.States.Hover, hover => hover.Color("accent")))
            .Kind(FrameKind.Dock)
            .Edge(FrameEdge.Top)
            .Height(28);

    // The gaps between the parts are the client's, so a drag on any of them moves the window.
    private static BoxBuilder Row(params PartBuilder[] children)
        => new BoxBuilder("titleRow")
            .Layout(BoxLayout.Row)
            .Fill("barFace")
            .Gap(6)
            .Padding(new Edges(3, 6, 3, 6))
            .Children(children);

    private static TextBuilder Key(string id, string label, string action)
        => new TextBuilder(id).Style("barKey").Name(label).Content(label)
            .Event(DesignVocabulary.Events.LeftClick, action);

    // One key per profile of the package: an open profile's key switches to its tab, a closed one opens it, and the active one is lit.
    // A package can hold hundreds of profiles, so the keys scroll and the caption keeps its place at the end.
    private static ScrollBuilder ProfileKeys()
        => new ScrollBuilder("profileKeysScroll")
            .Axis(ScrollAxis.Horizontal)
            .Width(new PartSize.Fill())
            .Children(ProfileKeyRow());

    private static RepeatBuilder ProfileKeyRow()
        => new RepeatBuilder("profileKeys")
            .Source(PackageProfiles)
            .Direction(RepeatDirection.Row)
            .Gap(2)
            .Template(new BoxBuilder("profileKeyPair")
                .Layout(BoxLayout.Row)
                .Children(
                    ProfileKey("switchKey", "switchProfile", """["==", "profileIsOpen", "1"]"""),
                    ProfileKey("openKey", "openProfile", """["==", "profileIsOpen", "0"]""")));

    private static TextBuilder ProfileKey(string id, string action, string appliesWhen)
        => new TextBuilder(id).Style("barKey").Content("&profileName")
            .AppliesWhile(Condition.Parse(appliesWhen))
            .State("current", Condition.Parse("""["==", "profileIsActive", "1"]"""))
            .When("current", current => current.Fill("keyLit").Color("accent"))
            .Event(DesignVocabulary.Events.LeftClick, action + ":&profileId");

    // The client keeps what each button does; the maximise part also answers the Snap Layouts hit test.
    private static UseBuilder CaptionButtons()
        => new UseBuilder("caption")
            .Component(WindowCaption)
            .Slot("minimise", CaptionKey("minimiseKey", "Min"))
            .Slot("maximise", CaptionKey("maximiseKey", "Max")
                .State("maximised", Condition.Parse("""["==", "windowIsMaximised", "1"]"""))
                .When("maximised", maximised => maximised.Fill("keyLit")))
            .Slot("close", CaptionKey("closeKey", "Exit").Fill("keyAmber"));

    private static TextBuilder CaptionKey(string id, string label)
        => new TextBuilder(id).Style("barKey").Width(36).Content(label)
            .State("away", Condition.Parse("""["==", "windowIsActive", "0"]"""))
            .When("away", away => away.Opacity(0.6));
}
