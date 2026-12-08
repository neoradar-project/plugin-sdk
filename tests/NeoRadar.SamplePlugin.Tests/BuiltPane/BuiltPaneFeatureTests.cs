using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NeoRadar.PluginSdk.Designs;
using NeoRadar.SamplePlugin.BuiltPane;
using NeoRadar.SamplePlugin.Tests.Fakes;
using Xunit;

namespace NeoRadar.SamplePlugin.Tests.BuiltPane;

public sealed class BuiltPaneFeatureTests
{
    [Fact]
    public void Initialize_RegistersTheThemeAndItsListReplacement()
    {
        FakeDesignsApi designs = new();
        BuiltPaneFeature feature = new(designs, new FakeLoggerApi());

        feature.Initialize();

        Assert.Equal("plugin:Sample:THEME_Showcase", feature.ThemeId);
        Assert.NotEmpty(designs.Themes.Single(theme => theme.Name == BuiltPaneFeature.ThemeName).Colours);
        PaneReference replaced = Assert.Single(designs.Replacements.Keys, key => key.ThemeId == feature.ThemeId).Reference;
        Assert.Equal(new PaneReference("list", BuiltPaneFeature.ReplacedList), replaced);
    }

    // The pane, its values and its rows name the contract by the full name the host returned.
    [Fact]
    public void Initialize_BuildsThePaneOverItsOwnContract_AndFillsIt()
    {
        FakeDesignsApi designs = new();
        BuiltPaneFeature feature = new(designs, new FakeLoggerApi());

        feature.Initialize();

        Assert.Equal("Sample.notes", feature.Contract);
        Assert.Equal("Sample.notes", Assert.Single(designs.Panes.Keys).Contract);
        Assert.Equal("Showcase notes", designs.Values[("Sample.notes", "heading")]);
        Assert.Equal(2, designs.Rows[("Sample.notes", "lines")].Count);
    }

    // Nothing in a package runs togglePane for a plugin's own contract, so a pane that waits for one is never seen.
    [Fact]
    public void NotesPane_NeverOpened_OpensWhenItAppears()
    {
        FakeDesignsApi designs = new();

        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();

        PaneBuilder notes = Assert.Single(designs.Panes.Values);
        PropertyInfo frame = typeof(PaneBuilder).GetProperty("Frame", BindingFlags.Instance | BindingFlags.NonPublic)!;
        List<KeyValuePair<string, object>> written = (List<KeyValuePair<string, object>>)frame.GetValue(notes)!;
        Assert.Contains(new KeyValuePair<string, object>("open", FrameOpen.Start), written);
    }

    // Without the contract's column width every header and cell sizes to its own text, so the headers run together.
    [Fact]
    public void ReplacementList_HeadersRanTogether_HeadersAndCellsTakeTheColumnWidth()
    {
        FakeDesignsApi designs = new();

        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();

        string written = Written(ListReplacement(designs));
        Assert.Contains("\"&columnTitle\"", written);
        Assert.Equal(2, written.Split("\"&columnWidth\"").Length - 1);
    }

    // The worked example shows every list behaviour today's list window has, so an author copies a whole list.
    [Theory]
    [InlineData("pane:sort:&columnName")]
    [InlineData("pane:clearSort")]
    [InlineData("pane:setSize:unlimited")]
    [InlineData("pane:setSize:max:10")]
    [InlineData("pane:toggleCollapse")]
    [InlineData("pane:togglePin")]
    [InlineData("pane:close")]
    [InlineData("pane:selectRow")]
    public void ReplacementList_RunsEachListAction(string action)
    {
        FakeDesignsApi designs = new();

        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();

        Assert.Contains($"\"{action}\"", Written(ListReplacement(designs)));
    }

    [Fact]
    public void ReplacementList_StylesTheSelectedRow_AndScrollsItsRows()
    {
        FakeDesignsApi designs = new();

        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();

        string written = Written(ListReplacement(designs));
        Assert.Contains("\"selected\"", written);
        Assert.Contains("\"scroll\"", written);
    }

    private static PaneBuilder ListReplacement(FakeDesignsApi designs)
        => Assert.Single(designs.Replacements, entry => entry.Key.Reference.Contract == "list").Value;

    private static string Written(PaneBuilder pane)
    {
        MethodInfo write = typeof(PaneBuilder).Assembly.GetType("NeoRadar.PluginSdk.Designs.WritePaneSubmission")!.GetMethod("Write")!;
        return System.Text.Encoding.UTF8.GetString((byte[])write.Invoke(null, [pane])!);
    }

    [Fact]
    public void Initialize_ThemeRefused_WarnsAndSubmitsNoReplacement()
    {
        FakeDesignsApi designs = new();
        designs.Themes.Add(new PluginThemeDefinition(BuiltPaneFeature.ThemeName, new System.Collections.Generic.Dictionary<string, PluginSdk.Rendering.RgbaColor>()));
        FakeLoggerApi logger = new();

        new BuiltPaneFeature(designs, logger).Initialize();

        Assert.DoesNotContain(designs.Replacements.Keys, key => key.Reference.Contract == "list");
        Assert.Contains(logger.Lines, line => line.Message.Contains("theme was refused"));
    }

    [Theory]
    [InlineData(BuiltPaneFeature.CaptionThemeName)]
    [InlineData(BuiltPaneFeature.CompactThemeName)]
    [InlineData(BuiltPaneFeature.BareThemeName)]
    public void Initialize_RegistersEachTitleRowTheme_ReplacingOnlyTheMainBar(string name)
    {
        FakeDesignsApi designs = new();

        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();

        Assert.Contains(designs.Themes, theme => theme.Name == name);
        KeyValuePair<(string ThemeId, PaneReference Reference), PaneBuilder> replacement =
            Assert.Single(designs.Replacements, entry => entry.Key.ThemeId == "plugin:Sample:THEME_" + name);
        Assert.Equal(new PaneReference("bar", "main"), replacement.Key.Reference);
    }

    [Fact]
    public void CaptionTheme_PlacesWindowCaptionWithItsThreeSlots_AndDrawsItsOwnProfileKeys()
    {
        string written = Bar(BuiltPaneFeature.CaptionThemeName);

        Assert.Contains("\"windowCaption\"", written);
        foreach (string slot in new[] { "minimise", "maximise", "close" })
        {
            Assert.Contains($"\"{slot}\"", written);
        }

        Assert.Contains("\"packageProfiles\"", written);
        Assert.Contains("\"&profileName\"", written);
        Assert.Contains("\"switchProfile:&profileId\"", written);
        Assert.Contains("\"openProfile:&profileId\"", written);
        Assert.Contains("profileIsActive", written);
        Assert.Contains("windowIsMaximised", written);
        Assert.Contains("windowIsActive", written);
    }

    [Fact]
    public void CaptionTheme_NamesTheActionsTheBarContractsCapabilitiesNeed()
    {
        string written = Bar(BuiltPaneFeature.CaptionThemeName);

        Assert.Contains("\"toggleConnectWindow\"", written);
        Assert.Contains("\"disconnect\"", written);
        Assert.Contains("\"showGeneralSettings\"", written);
    }

    [Fact]
    public void CompactTheme_PlacesCompactCaption_AndNoWindowCaptionOrProfileRepeat()
    {
        string written = Bar(BuiltPaneFeature.CompactThemeName);

        Assert.Contains("\"compactCaption\"", written);
        Assert.Contains("\"&utcTimeHoursMinutes\"", written);
        Assert.DoesNotContain("windowCaption", written);
        Assert.DoesNotContain("packageProfiles", written);
    }

    [Fact]
    public void BareTheme_HasNoCaptionAndNoNativeChrome()
    {
        string written = Bar(BuiltPaneFeature.BareThemeName);

        Assert.DoesNotContain("windowCaption", written);
        Assert.DoesNotContain("compactCaption", written);
        Assert.DoesNotContain("native", written);
        Assert.Contains("\"toggleConnectWindow\"", written);
    }

    [Fact]
    public void Initialize_TitleRowThemeRefused_WarnsAndSubmitsNoReplacementForIt()
    {
        FakeDesignsApi designs = new();
        designs.Themes.Add(new PluginThemeDefinition(BuiltPaneFeature.BareThemeName, new Dictionary<string, PluginSdk.Rendering.RgbaColor>()));
        FakeLoggerApi logger = new();

        new BuiltPaneFeature(designs, logger).Initialize();

        Assert.DoesNotContain(designs.Replacements.Keys, key => key.ThemeId == "plugin:Sample:THEME_" + BuiltPaneFeature.BareThemeName);
        Assert.Contains(logger.Lines, line => line.Message.Contains($"The {BuiltPaneFeature.BareThemeName} theme was refused"));
    }

    private static string Bar(string themeName)
    {
        FakeDesignsApi designs = new();
        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();
        return Written(designs.Replacements[("plugin:Sample:THEME_" + themeName, new PaneReference("bar", "main"))]);
    }
}
