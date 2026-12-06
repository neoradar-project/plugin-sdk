using System;
using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

// One pane's builder calls as UTF-8 JSON, and the bytes of each image they name, keyed by its assets/ path.
internal sealed record PaneRecording(ReadOnlyMemory<byte> Json, IReadOnlyDictionary<string, ReadOnlyMemory<byte>> Assets);
