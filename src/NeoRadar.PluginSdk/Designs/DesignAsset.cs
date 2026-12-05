using System;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents the bytes of an image a pane names under <c>assets/</c>, which the client checks and decodes.
/// </summary>
public sealed class DesignAsset
{
    private DesignAsset(byte[] bytes) => Bytes = bytes;

    internal ReadOnlyMemory<byte> Bytes { get; }

    /// <summary>
    /// Creates an asset from a copy of an image file's bytes.
    /// </summary>
    public static DesignAsset FromBytes(ReadOnlySpan<byte> bytes) => new(bytes.ToArray());
}
