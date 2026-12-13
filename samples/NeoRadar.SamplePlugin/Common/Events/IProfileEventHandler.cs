using NeoRadar.PluginSdk.Display;
using NeoRadar.PluginSdk.Settings;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>The client loaded a different profile or changed its display settings or open profiles; on the UI thread.</summary>
internal interface IProfileEventHandler
{
    void OnActiveProfileChanged(ActiveProfileChangedEvent evt) { }

    void OnDisplaySettingsChanged(DisplaySettingsChangedEvent evt) { }

    void OnOpenProfilesChanged(OpenProfilesChangedEvent evt) { }
}
