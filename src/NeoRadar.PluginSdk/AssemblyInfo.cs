using System.Runtime.CompilerServices;

// The plugin runtime reads a built pane's recording, which no public member exposes; the tests read it to check the writer.
[assembly: InternalsVisibleTo("NeoRadar.PluginRuntime")]
[assembly: InternalsVisibleTo("NeoRadar.PluginSdk.Tests")]
