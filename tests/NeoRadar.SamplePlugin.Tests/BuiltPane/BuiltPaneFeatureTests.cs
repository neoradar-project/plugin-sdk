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
        Assert.NotEmpty(Assert.Single(designs.Themes).Colours);
        PaneReference replaced = Assert.Single(designs.Replacements.Keys).Reference;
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

        string written = Written(Assert.Single(designs.Replacements.Values));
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

        Assert.Contains($"\"{action}\"", Written(Assert.Single(designs.Replacements.Values)));
    }

    [Fact]
    public void ReplacementList_StylesTheSelectedRow_AndScrollsItsRows()
    {
        FakeDesignsApi designs = new();

        new BuiltPaneFeature(designs, new FakeLoggerApi()).Initialize();

        string written = Written(Assert.Single(designs.Replacements.Values));
        Assert.Contains("\"selected\"", written);
        Assert.Contains("\"scroll\"", written);
    }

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

        Assert.Empty(designs.Replacements);
        Assert.Contains(logger.Lines, line => line.Message.Contains("theme was refused"));
    }
}
