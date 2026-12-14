using System.Text;
using NeoRadar.PluginSdk.Designs;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

// A pane's menus cross with it, each entry an object whose first member names its kind, as the client's reader takes them.
public sealed class MenuWireTests
{
    [Fact]
    public void Menus_WriteEveryEntryKind_InCallOrder_BeforeTheRoot()
    {
        Condition open = Condition.Parse("[\"==\",\"profileIsOpen\",\"1\"]");
        Condition active = Condition.Parse("[\"==\",\"profileIsActive\",\"1\"]");
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main"))
            .Menus(
                new MenuBuilder("profile")
                    .Header("Open")
                    .Generated(MenuSections.PackageProfiles, "switchProfile:&profileId", when: open, isOn: active, label: "&profileId")
                    .Separator()
                    .Action("showNewProfile", "New Profile")
                    .Action("toggleActiveAirports", icon: "icon:Plane", isEnabled: Condition.Parse("[\"==\",\"connectionState\",\"connected\"]"))
                    .Submenu("ranges", "Range"),
                new MenuBuilder("ranges").Value("40", "setRange:&entryValue", "40 NM", isOn: Condition.Parse("[\"==\",\"mapRange\",\"40\"]")))
            .Root(new BoxBuilder("key").Event(DesignVocabulary.Events.LeftClick, "menu:profile"));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal(
            "{\"reference\":\"bar:main\",\"menus\":{"
            + "\"profile\":{\"entries\":["
            + "{\"header\":\"Open\"},"
            + "{\"generated\":\"packageProfiles\",\"action\":\"switchProfile:&profileId\",\"label\":\"&profileId\",\"when\":[\"==\",\"profileIsOpen\",\"1\"],\"isOn\":[\"==\",\"profileIsActive\",\"1\"]},"
            + "{\"separator\":true},"
            + "{\"action\":\"showNewProfile\",\"label\":\"New Profile\"},"
            + "{\"action\":\"toggleActiveAirports\",\"icon\":\"icon:Plane\",\"isEnabled\":[\"==\",\"connectionState\",\"connected\"]},"
            + "{\"submenu\":\"ranges\",\"label\":\"Range\"}]},"
            + "\"ranges\":{\"entries\":[{\"value\":\"40\",\"action\":\"setRange:&entryValue\",\"label\":\"40 NM\",\"isOn\":[\"==\",\"mapRange\",\"40\"]}]}},"
            + "\"root\":{\"box\":\"key\",\"events\":{\"leftClick\":\"menu:profile\"}}}",
            json);
    }

    [Fact]
    public void AMenusMinWidth_IsWrittenBeforeItsEntries_InEachUnit()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main")).Menus(
            new MenuBuilder("window").MinWidth(new Length(96)).Action("pane:close", "Close"),
            new MenuBuilder("narrow").MinWidth(new Length(40, LengthUnit.DevicePixel)).Separator());

        Assert.Equal(
            "{\"reference\":\"bar:main\",\"menus\":{"
            + "\"window\":{\"minWidth\":96,\"entries\":[{\"action\":\"pane:close\",\"label\":\"Close\"}]},"
            + "\"narrow\":{\"minWidth\":\"40px\",\"entries\":[{\"separator\":true}]}}}",
            Encoding.UTF8.GetString(pane.Record().Json.Span));
    }

    [Fact]
    public void GeneratedEntry_WithNoActionOrConditions_WritesItsSectionAlone()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main")).Menus(new MenuBuilder("lists").Generated(MenuSections.Lists));

        Assert.Equal(
            "{\"reference\":\"bar:main\",\"menus\":{\"lists\":{\"entries\":[{\"generated\":\"lists\"}]}}}",
            Encoding.UTF8.GetString(pane.Record().Json.Span));
    }

    [Fact]
    public void AChatChannelsEntry_WritesItsSection_AndItsActionOverTheRowsValue()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main"))
            .Menus(new MenuBuilder("channels").Generated(MenuSections.ChatChannels, "selectChatChannel:&entryValue"));

        Assert.Equal(
            "{\"reference\":\"bar:main\",\"menus\":{\"channels\":{\"entries\":[{\"generated\":\"chatChannels\",\"action\":\"selectChatChannel:&entryValue\"}]}}}",
            Encoding.UTF8.GetString(pane.Record().Json.Span));
    }

    // NERC's Open lists the package's profiles in folder submenus, the client making one per folder path.
    [Fact]
    public void AGroupedEntry_WritesItsGroupKeyAndSeparator_AfterItsLabel()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main")).Menus(new MenuBuilder("openProfile")
            .GeneratedInGroups(MenuSections.PackageProfiles, "profileFolder", "/", "openProfile:&profileId", label: "&profileName"));

        Assert.Equal(
            "{\"reference\":\"bar:main\",\"menus\":{\"openProfile\":{\"entries\":[{\"generated\":\"packageProfiles\",\"action\":\"openProfile:&profileId\","
            + "\"label\":\"&profileName\",\"groupBy\":\"profileFolder\",\"groupSeparator\":\"/\"}]}}}",
            Encoding.UTF8.GetString(pane.Record().Json.Span));
    }

    [Fact]
    public void AnEntrysOptions_AreWrittenAfterItsConditions_AndNoneWritesNothing()
    {
        Condition mine = Condition.Parse("[\"==\",\"callsign\",\"BAW1\"]");
        MenuEntryOptions all = new() { When = mine, Unavailable = UnavailableRow.Disable, Detail = "&futureOwnerID", KeepOpen = true, WhenEmpty = "None" };
        MenuBuilder menu = new MenuBuilder("callsignMenu")
            .Action("a", all, "A", "icon:Plus", mine, mine)
            .Action("b", new MenuEntryOptions { Unavailable = UnavailableRow.Hide })
            .Note("Text", mine)
            .Note("&callsign")
            .Submenu("more", "More", mine)
            .Generated(MenuSections.TagItemGroups, all)
            .GeneratedInGroups(MenuSections.PackageProfiles, "profileFolder", all, "/")
            .Value("1", "c:&entryValue", all, "One");

        const string Conditions = "\"when\":[\"==\",\"callsign\",\"BAW1\"]";
        const string Terms = Conditions + ",\"unavailable\":\"disable\",\"detail\":\"&futureOwnerID\",\"keepOpen\":true";
        Assert.Equal(
            "{\"menus\":{\"callsignMenu\":{\"entries\":["
            + "{\"action\":\"a\",\"label\":\"A\",\"icon\":\"icon:Plus\"," + Conditions
            + ",\"isOn\":[\"==\",\"callsign\",\"BAW1\"],\"isEnabled\":[\"==\",\"callsign\",\"BAW1\"],\"unavailable\":\"disable\",\"detail\":\"&futureOwnerID\",\"keepOpen\":true},"
            + "{\"action\":\"b\",\"unavailable\":\"hide\"},"
            + "{\"note\":\"Text\"," + Conditions + "},"
            + "{\"note\":\"&callsign\"},"
            + "{\"submenu\":\"more\",\"label\":\"More\"," + Conditions + "},"
            + "{\"generated\":\"tagItemGroups\"," + Terms + ",\"whenEmpty\":\"None\"},"
            + "{\"generated\":\"packageProfiles\",\"groupBy\":\"profileFolder\",\"groupSeparator\":\"/\"," + Terms + ",\"whenEmpty\":\"None\"},"
            + "{\"value\":\"1\",\"action\":\"c:&entryValue\",\"label\":\"One\"," + Terms + "}]}}}",
            Encoding.UTF8.GetString(menu.Record()));
    }

    // The client refuses the word with a finding, so it is written, never thrown.
    [Fact]
    public void AnUnavailableWordThatIsNone_IsWrittenAsTextTheClientRefuses()
        => Assert.Equal(
            "{\"menus\":{\"m\":{\"entries\":[{\"action\":\"a\",\"unavailable\":\"UnavailableRow 99\"}]}}}",
            Encoding.UTF8.GetString(new MenuBuilder("m").Action("a", new MenuEntryOptions { Unavailable = (UnavailableRow)99 }).Record()));

    // Each call compiled before an entry took options, when the null could only be a label, an action or a separator.
    [Fact]
    public void ANullAfterTheRequiredArguments_IsNoLabelActionOrSeparator_NotMissingOptions()
        => Assert.Equal(
            "{\"menus\":{\"m\":{\"entries\":[{\"action\":\"a\"},{\"value\":\"1\",\"action\":\"b\"},{\"generated\":\"lists\"},"
            + "{\"generated\":\"lists\",\"groupBy\":\"key\"}]}}}",
            Encoding.UTF8.GetString(
                new MenuBuilder("m").Action("a", null).Value("1", "b", null).Generated(MenuSections.Lists, null).GeneratedInGroups(MenuSections.Lists, "key", null).Record()));

    // A null threw as the menu was written, and the plugin lost the whole submission.
    [Fact]
    public void NullOptions_AreNoOptions()
        => Assert.Equal(
            "{\"menus\":{\"m\":{\"entries\":[{\"action\":\"a\",\"label\":\"A\"},{\"value\":\"1\",\"action\":\"b\"},{\"generated\":\"lists\"},"
            + "{\"generated\":\"lists\",\"groupBy\":\"key\"}]}}}",
            Encoding.UTF8.GetString(
                new MenuBuilder("m")
                    .Action("a", options: null!, "A")
                    .Value("1", "b", options: null!)
                    .Generated(MenuSections.Lists, options: null!)
                    .GeneratedInGroups(MenuSections.Lists, "key", options: null!)
                    .Record()));

    [Fact]
    public void AMenuNoPaneCarries_IsWrittenWithNoReference_AndItsMinWidth()
        => Assert.Equal(
            "{\"menus\":{\"callsignMenu\":{\"minWidth\":96,\"entries\":[]}}}",
            Encoding.UTF8.GetString(new MenuBuilder("callsignMenu").MinWidth(new Length(96)).Record()));

    // Nothing is checked here: a name the client refuses still crosses, so the client's finding names it.
    [Fact]
    public void ReservedMenuName_AndUnknownSection_StillCross()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main")).Menus(new MenuBuilder("close").Generated("nothing"));

        Assert.Equal(
            "{\"reference\":\"bar:main\",\"menus\":{\"close\":{\"entries\":[{\"generated\":\"nothing\"}]}}}",
            Encoding.UTF8.GetString(pane.Record().Json.Span));
    }
}
