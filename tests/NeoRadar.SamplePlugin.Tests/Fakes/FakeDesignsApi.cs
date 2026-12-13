using System.Collections.Generic;
using NeoRadar.PluginSdk.Designs;

namespace NeoRadar.SamplePlugin.Tests.Fakes;

internal sealed class FakeDesignsApi : IDesignsApi
{
    public List<PluginThemeDefinition> Themes { get; } = new();

    public Dictionary<(string ThemeId, PaneReference Reference), PaneBuilder> Replacements { get; } = new();

    public Dictionary<(string ThemeId, string Name), MenuBuilder> Menus { get; } = new();

    public List<PaneContractDefinition> Contracts { get; } = new();

    public Dictionary<PaneReference, PaneBuilder> Panes { get; } = new();

    public Dictionary<(string Contract, string Key), string> Values { get; } = new();

    public Dictionary<(string Contract, string Source), IReadOnlyList<IReadOnlyDictionary<string, string>>> Rows { get; } = new();

    public List<string> Failed { get; } = new();

    public string RegisterTheme(PluginThemeDefinition theme)
    {
        if (Themes.Exists(t => t.Name == theme.Name)) return string.Empty;
        Themes.Add(theme);
        return "plugin:Sample:THEME_" + theme.Name;
    }

    public bool SubmitReplacement(string themeId, PaneBuilder pane)
    {
        if (!Themes.Exists(t => "plugin:Sample:THEME_" + t.Name == themeId)) return false;
        Replacements[(themeId, pane.Reference)] = pane;
        return true;
    }

    public bool SubmitMenu(string themeId, MenuBuilder menu)
    {
        if (!Themes.Exists(t => "plugin:Sample:THEME_" + t.Name == themeId)) return false;
        Menus[(themeId, menu.Name)] = menu;
        return true;
    }

    public string RegisterContract(PaneContractDefinition contract)
    {
        if (contract.Name.Contains('.') || contract.Name.Contains(':')) return string.Empty;
        if (Contracts.Exists(c => c.Name == contract.Name)) return string.Empty;
        Contracts.Add(contract);
        return "Sample." + contract.Name;
    }

    public bool SubmitPane(PaneBuilder pane)
    {
        if (!Contracts.Exists(c => "Sample." + c.Name == pane.Contract)) return false;
        Panes[pane.Reference] = pane;
        return true;
    }

    public bool SetValue(string contract, string key, string value)
    {
        if (!Contracts.Exists(c => "Sample." + c.Name == contract)) return false;
        Values[(contract, key)] = value ?? string.Empty;
        return true;
    }

    public bool SetRows(string contract, string source, IReadOnlyList<IReadOnlyDictionary<string, string>> rows)
    {
        if (!Contracts.Exists(c => "Sample." + c.Name == contract)) return false;
        Rows[(contract, source)] = rows;
        return true;
    }

    public bool ReportFailed(string contract)
    {
        if (!Contracts.Exists(c => "Sample." + c.Name == contract)) return false;
        Failed.Add(contract);
        return true;
    }
}
