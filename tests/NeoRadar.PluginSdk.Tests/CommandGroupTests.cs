using System.Collections.Generic;
using NeoRadar.PluginSdk.Chat;
using Xunit;

namespace NeoRadar.PluginSdk.Tests;

public sealed class CommandGroupTests
{
    private static readonly CommandDefinition s_definition = new("Starts the agent", []);

    private readonly RecordingChatApi _chat = new();
    private readonly NoopProvider _provider = new();

    private IChatApi Chat => _chat;

    [Fact]
    public void Register_RegistersThePrefixASpaceAndTheName_AndReturnsTheHostsId()
    {
        ICommandGroup group = Chat.CreateCommandGroup("rampagent");

        string id = group.Register("start", s_definition, _provider);

        Assert.Equal("id:rampagent start", id);
        (string name, CommandDefinition definition, ICommandProvider provider) = Assert.Single(_chat.Registered);
        Assert.Equal("rampagent start", name);
        Assert.Same(s_definition, definition);
        Assert.Same(_provider, provider);
    }

    [Fact]
    public void Register_ReturnsAnEmptyString_WhenTheHostRefusesTheCommand()
    {
        _chat.Refuses = true;

        Assert.Equal(string.Empty, Chat.CreateCommandGroup("rampagent").Register("start", s_definition, _provider));
        Assert.Single(_chat.Registered);
    }

    [Theory]
    [InlineData(null, "start")]
    [InlineData("", "start")]
    [InlineData(" ", "start")]
    [InlineData("rampagent ", "start")]
    [InlineData(" rampagent", "start")]
    [InlineData("rampagent", null)]
    [InlineData("rampagent", "")]
    [InlineData("rampagent", " start")]
    [InlineData("rampagent", "start ")]
    public void Register_ABlankOrPaddedPrefixOrName_IsRefused_AndNeverReachesTheHost(string? prefix, string? name)
    {
        Assert.Equal(string.Empty, Chat.CreateCommandGroup(prefix!).Register(name!, s_definition, _provider));
        Assert.Empty(_chat.Registered);
    }

    // Implements no CreateCommandGroup, as a plugin's own fake written before it does not.
    private sealed class RecordingChatApi : IChatApi
    {
        public List<(string Name, CommandDefinition Definition, ICommandProvider Provider)> Registered { get; } = [];

        public bool Refuses { get; set; }

        public string RegisterCommand(string name, CommandDefinition definition, ICommandProvider provider)
        {
            Registered.Add((name, definition, provider));
            return Refuses ? string.Empty : "id:" + name;
        }

        public bool UnregisterCommand(string commandId) => false;

        public bool SendClientMessage(ClientTextMessageEvent message) => false;
    }

    private sealed class NoopProvider : ICommandProvider
    {
        public CommandResult Execute(string commandId, IReadOnlyList<string> args) => new(true);
    }
}
