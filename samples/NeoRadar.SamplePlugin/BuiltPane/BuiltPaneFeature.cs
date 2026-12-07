using System.Collections.Generic;
using NeoRadar.PluginSdk.Designs;
using NeoRadar.PluginSdk.Logger;
using NeoRadar.PluginSdk.Rendering;
using NeoRadar.SamplePlugin.Common;

namespace NeoRadar.SamplePlugin.BuiltPane;

/// <summary>The worked example of the design blocks: a theme whose built list replaces one of the client's, and a pane over a contract of the plugin's own.</summary>
/// <remarks>The replacement applies only while a controller, a pin or a system chooses the theme.</remarks>
internal sealed class BuiltPaneFeature : IFeature
{
    public const string ThemeName = "Showcase";

    public const string ContractName = "notes";

    /// <summary>The package list the theme's list stands in for; the client holds it inert where the package has no such list.</summary>
    public const string ReplacedList = "Sector";

    private readonly IDesignsApi _designs;
    private readonly ILoggerApi _logger;

    public BuiltPaneFeature(IDesignsApi designs, ILoggerApi logger)
    {
        _designs = designs;
        _logger = logger;
    }

    /// <summary>The name of the theme whose bar draws its own profile keys and caption buttons.</summary>
    public const string CaptionThemeName = "Showcase Caption";

    /// <summary>The name of the theme whose bar places the client's compact caption.</summary>
    public const string CompactThemeName = "Showcase Compact";

    /// <summary>The name of the theme whose bar has no caption, so the client keeps its own above it.</summary>
    public const string BareThemeName = "Showcase Bare";

    public string ThemeId { get; private set; } = string.Empty;

    public string Contract { get; private set; } = string.Empty;

    public void Initialize()
    {
        ThemeId = _designs.RegisterTheme(new PluginThemeDefinition(ThemeName, Colours()));
        if (ThemeId.Length == 0)
        {
            _logger.Warning($"The {ThemeName} theme was refused; its list is not offered.");
        }
        else if (!_designs.SubmitReplacement(ThemeId, ShowcaseDesigns.List(new PaneReference("list", ReplacedList))))
        {
            _logger.Warning($"The {ThemeName} theme's list was refused.");
        }

        RegisterTitleRow(CaptionThemeName, ShowcaseTitleRows.Caption());
        RegisterTitleRow(CompactThemeName, ShowcaseTitleRows.Compact());
        RegisterTitleRow(BareThemeName, ShowcaseTitleRows.Bare());

        Contract = _designs.RegisterContract(new PaneContractDefinition(
            ContractName,
            [new PaneContractKey("heading"), new PaneContractKey("text", "lines")],
            ["lines"]));
        if (Contract.Length == 0)
        {
            _logger.Warning($"The {ContractName} contract was refused; its pane is not built.");
            return;
        }

        _designs.SubmitPane(ShowcaseDesigns.Notes(new PaneReference(Contract)));
        _designs.SetValue(Contract, "heading", "Showcase notes");
        _designs.SetRows(Contract, "lines",
        [
            new Dictionary<string, string> { ["text"] = "Built on the client's design blocks" },
            new Dictionary<string, string> { ["text"] = "Values pushed by the plugin" },
        ]);
    }

    private void RegisterTitleRow(string name, PaneBuilder bar)
    {
        string id = _designs.RegisterTheme(new PluginThemeDefinition(name, Colours()));
        if (id.Length == 0)
        {
            _logger.Warning($"The {name} theme was refused; its title row is not offered.");
        }
        else if (!_designs.SubmitReplacement(id, bar))
        {
            _logger.Warning($"The {name} theme's title row was refused.");
        }
    }

    public void Shutdown()
    {
    }

    // A dark slate set over the Default theme's names; a name left out keeps its Default colour.
    private static Dictionary<string, RgbaColor> Colours() => new()
    {
        ["FG1"] = RgbaColor.FromBytes(0xE6, 0xEE, 0xF2),
        ["FG2"] = RgbaColor.FromBytes(0x8A, 0x9A, 0xA4),
        ["Window"] = RgbaColor.FromBytes(0x1A, 0x22, 0x28),
        ["Border0"] = RgbaColor.FromBytes(0x3A, 0x48, 0x52),
    };
}
