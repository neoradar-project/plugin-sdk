namespace NeoRadar.PluginSdk.Chat;

/// <summary>
/// Provides registration of chat commands that share the prefix given to <see cref="IChatApi.CreateCommandGroup"/>.
/// </summary>
public interface ICommandGroup
{
    /// <summary>
    /// Registers a chat command typed as the group's prefix, a space and the name.
    /// </summary>
    /// <remarks>
    /// The rules of <see cref="IChatApi.RegisterCommand"/> apply to the whole name, and
    /// <see cref="IChatApi.UnregisterCommand"/> removes the command.
    /// </remarks>
    /// <returns>
    /// The command id, or an empty string if the prefix or the name is blank or has leading or trailing whitespace, or
    /// the whole name is invalid, reserved or already taken.
    /// </returns>
    string Register(string name, CommandDefinition definition, ICommandProvider provider);
}
