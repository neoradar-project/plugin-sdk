using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Actions;

/// <summary>
/// Provides the client's actions, the things a hotkey, a chat <c>.do</c> or a Stream Deck key can trigger.
/// </summary>
/// <remarks>
/// A reference is an action's name, <c>name:argument</c> for one that takes an argument (<c>toggleFilter:prim</c>), or a
/// plugin menu entry's <c>plugin:</c> id. Names compare without case.
/// </remarks>
public interface IActionApi
{
    /// <summary>
    /// Gets every action the client offers now, its own and the loaded plugins' menu entries.
    /// </summary>
    IReadOnlyList<ClientAction> GetActions();

    /// <summary>
    /// Runs an action on the UI thread, as a hotkey does.
    /// </summary>
    /// <returns>
    /// True when the reference names an action and the run was queued; false otherwise. An action that then refuses
    /// says why in the client log.
    /// </returns>
    bool Run(string reference);

    /// <summary>
    /// Gets whether a toggle action is on.
    /// </summary>
    /// <returns>The state, or null when the reference names no toggle.</returns>
    bool? IsOn(string reference);
}
