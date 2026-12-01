using System.Collections.Generic;
using NeoRadar.PluginSdk.Chat;

namespace NeoRadar.SamplePlugin.Commands;

/// <summary>One chat command: its name (after the group's prefix, if it has one), what the host validates, and what it does.</summary>
internal interface ISampleCommand
{
    string Name { get; }

    CommandDefinition Definition { get; }

    CommandResult Execute(IReadOnlyList<string> args);
}
