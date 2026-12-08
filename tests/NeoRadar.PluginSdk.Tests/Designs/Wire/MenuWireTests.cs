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
