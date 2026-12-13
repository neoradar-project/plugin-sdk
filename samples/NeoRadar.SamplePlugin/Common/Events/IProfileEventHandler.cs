using NeoRadar.PluginSdk.Display;
using NeoRadar.PluginSdk.Profiles;
using NeoRadar.PluginSdk.Settings;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>The client loaded a different profile, changed its display settings, or opened, closed or switched a profile.</summary>
internal interface IProfileEventHandler
{
    void OnActiveProfileChanged(ActiveProfileChangedEvent evt) { }

    void OnProfilesChanged(ProfilesChangedEvent evt) { }

    void OnDisplaySettingsChanged(DisplaySettingsChangedEvent evt) { }

    void OnOpenProfilesChanged(OpenProfilesChangedEvent evt) { }
}
