using System;
using System.Collections.Generic;
using NeoRadar.PluginSdk.Aircraft;
using NeoRadar.PluginSdk.Chat;
using NeoRadar.PluginSdk.Logger;
using NeoRadar.SamplePlugin.Commands.Events;
using NeoRadar.SamplePlugin.Common;
using NeoRadar.SamplePlugin.Common.Events;

namespace NeoRadar.SamplePlugin.Commands;

/// <summary>Chat commands whose parameters the host checks before the plugin sees them.</summary>
internal sealed class CommandsFeature : IFeature, ICommandProvider
{
    private const string SampleGroup = "sample";
    private const string ChatGroup = "sampleChat";

    private readonly IChatApi _chat;
    private readonly ILoggerApi _logger;
    private readonly IPluginEventBus _bus;
    private readonly ISampleCommand[] _commands;
    private readonly ISampleCommand[] _sampleCommands;
    private readonly ISampleCommand[] _chatCommands;
    private readonly Dictionary<string, ISampleCommand> _byId = new(StringComparer.Ordinal);

    public CommandsFeature(IChatApi chat, IAircraftApi aircraft, ILoggerApi logger, IPluginEventBus bus)
    {
        _chat = chat;
        _logger = logger;
        _bus = bus;
        _commands =
        [
            new PingCommand(),
            new EchoCommand(),
            new AircraftCountCommand(aircraft),
            new SwitchCommand(),
            new CallsignPatternCommand(),
        ];
        _sampleCommands = [new TestCommand()];
        _chatCommands =
        [
            new ChatSystemProbeCommand(chat),
            new ChatChannelProbeCommand(chat),
        ];
    }

    public void Initialize()
    {
        List<string> lines = [];
        foreach (ISampleCommand command in _commands)
        {
            string id = _chat.RegisterCommand(command.Name, command.Definition, this);
            Keep(id, command, command.Name, lines);
        }

        RegisterGroup(SampleGroup, _sampleCommands, lines);
        RegisterGroup(ChatGroup, _chatCommands, lines);

        lines.Insert(0, $"{_byId.Count} of {lines.Count} commands registered:");
        _bus.Publish(new CommandsListed(lines));
    }

    public void Shutdown()
    {
        foreach (string id in _byId.Keys) _chat.UnregisterCommand(id);
        _byId.Clear();
    }

    // Client thread; a throw here is a fault and 250 ms is a slow strike, so it catches and stays short.
    public CommandResult Execute(string commandId, IReadOnlyList<string> args)
    {
        if (!_byId.TryGetValue(commandId, out ISampleCommand? command))
            return new CommandResult(false, "Unknown command");

        try
        {
            return command.Execute(args);
        }
        catch (Exception ex)
        {
            _logger.Error($"Commands: {commandId} failed: {ex}");
            return new CommandResult(false, $"Error: {ex.Message}");
        }
    }

    private void RegisterGroup(string prefix, ISampleCommand[] commands, List<string> lines)
    {
        ICommandGroup group = _chat.CreateCommandGroup(prefix);
        foreach (ISampleCommand command in commands)
        {
            string id = group.Register(command.Name, command.Definition, this);
            Keep(id, command, $"{prefix} {command.Name}", lines);
        }
    }

    private void Keep(string id, ISampleCommand command, string typedName, List<string> lines)
    {
        lines.Add($"  .{typedName}: {command.Definition.Description}");
        if (id.Length == 0)
            _logger.Warning($"Commands: .{typedName} was refused (reserved, taken, or a parameter rule is invalid)");
        else
            _byId[id] = command;
    }
}
