using NeoRadar.PluginSdk.Actions;
using NeoRadar.PluginSdk.Menu;

namespace NeoRadar.SamplePlugin.Common.Events;

/// <summary>Clicks on the plugin's menu entries and changes of the client's toggle actions, on client threads.</summary>
internal interface IMenuEventHandler
{
    void OnMenuItemClicked(MenuItemClickedEvent evt) { }

    void OnActionStateChanged(ActionStateChangedEvent evt) { }
}
