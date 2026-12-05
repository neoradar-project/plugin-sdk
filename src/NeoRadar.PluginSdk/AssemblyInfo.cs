using System.Runtime.CompilerServices;

// The plugin runtime reads a built pane's recording, which no public member exposes.
[assembly: InternalsVisibleTo("NeoRadar.PluginRuntime")]
