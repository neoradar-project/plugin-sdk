namespace NeoRadar.PluginSdk.Chat;

internal sealed class CommandGroup : ICommandGroup
{
    private readonly IChatApi _chat;
    private readonly string _prefix;

    public CommandGroup(IChatApi chat, string prefix)
    {
        _chat = chat;
        _prefix = prefix;
    }

    public string Register(string name, CommandDefinition definition, ICommandProvider provider)
        => IsTrimmedText(_prefix) && IsTrimmedText(name)
            ? _chat.RegisterCommand($"{_prefix} {name}", definition, provider)
            : string.Empty;

    private static bool IsTrimmedText(string? text) => !string.IsNullOrWhiteSpace(text) && text.Trim().Length == text.Length;
}
