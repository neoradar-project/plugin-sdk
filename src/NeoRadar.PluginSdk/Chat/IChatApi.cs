using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Chat;

/// <summary>
/// Provides the handler the host calls when a command registered with <see cref="IChatApi.RegisterCommand"/> runs.
/// </summary>
public interface ICommandProvider
{
    /// <summary>
    /// Runs a registered command with the arguments the controller typed.
    /// </summary>
    CommandResult Execute(string commandId, IReadOnlyList<string> args);
}

/// <summary>
/// Provides chat commands and local chat messages.
/// </summary>
public interface IChatApi
{
    /// <summary>
    /// Registers a chat command.
    /// </summary>
    /// <remarks>A name is refused when it is, or its first word is, any built-in command name: audio, center, chat, clear, cpdlc, design, dev, do, find, inf, msg, rings, vis, wallop, wx.</remarks>
    /// <returns>The command id, or an empty string if the name is invalid, reserved or already taken.</returns>
    string RegisterCommand(string name, CommandDefinition definition, ICommandProvider provider);

    /// <summary>
    /// Creates a group that registers chat commands under a shared prefix.
    /// </summary>
    /// <remarks>The group does not reserve the prefix, so another plugin can register commands under it.</remarks>
    /// <param name="prefix">The text typed before each command's name, without the dot.</param>
    ICommandGroup CreateCommandGroup(string prefix) => new CommandGroup(this, prefix);

    /// <summary>
    /// Removes a chat command this plugin registered.
    /// </summary>
    /// <returns>False if the command id is unknown or names another plugin's command.</returns>
    bool UnregisterCommand(string commandId);

    /// <summary>
    /// Posts a message to this client's chat without sending it to the network.
    /// </summary>
    /// <remarks>Rate limited to roughly one call per second per plugin.</remarks>
    /// <returns>
    /// False if the call was throttled, so the plugin can retry or queue the message, or if the client refused the
    /// message's <see cref="ClientTextMessageEvent.Channel"/> name.
    /// </returns>
    bool SendClientMessage(ClientTextMessageEvent message);
}
