using System.Linq;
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

    // CDS-D282: the pane, its values and its rows name the contract by the full name the host returned.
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
