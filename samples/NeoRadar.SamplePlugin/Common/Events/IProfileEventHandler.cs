using NeoRadar.PluginSdk.Profiles;
using NeoRadar.PluginSdk.Settings;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>The client loaded a different profile, or a profile opened, closed or became active.</summary>
internal interface IProfileEventHandler
{
    void OnActiveProfileChanged(ActiveProfileChangedEvent evt) { }

    void OnProfilesChanged(ProfilesChangedEvent evt) { }
}
