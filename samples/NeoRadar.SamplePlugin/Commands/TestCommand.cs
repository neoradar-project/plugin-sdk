using System.Collections.Generic;
using NeoRadar.PluginSdk.Chat;

namespace NeoRadar.SamplePlugin.Commands;

internal sealed class TestCommand : ISampleCommand
{
    public string Name => "test";

    public CommandDefinition Definition => new(
        Description: "Shows the arguments it received, up to two.",
        Parameters:
        [
            new CommandParameter(Name: "first", Type: ParameterType.String),
            new CommandParameter(Name: "second", Type: ParameterType.String),
        ]);

    public CommandResult Execute(IReadOnlyList<string> args)
        => new(true, args.Count == 0 ? "Test ran with no arguments" : $"Test ran with: {string.Join(", ", args)}");
}
