using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a pane: its frame, its root part, and the tokens, styles, patterns and images its parts name.
/// </summary>
/// <remarks>
/// The builder records each call and the client replays them into its own builders, which refuse a value out of range
/// with a finding in the plugin's log. Every frame value is fixed, and one left unset takes the contract's default. A
/// colour name the pane's tokens lack is read from the active theme's colours, spelt as the theme spells it.
/// </remarks>
public sealed class PaneBuilder
{
    /// <summary>
    /// The most tokens, styles or patterns one pane may have.
    /// </summary>
    public const int MostNamed = 2000;

    /// <summary>
    /// Creates a builder for the pane a reference names.
    /// </summary>
    /// <param name="contract">The contract a second pane is over, or null for the reference's own.</param>
    public PaneBuilder(PaneReference reference, string? contract = null)
    {
        Reference = reference;
        Contract = contract ?? reference.Contract;
        WrittenContract = contract;
    }

    /// <summary>
    /// Gets the pane this builder stands for.
    /// </summary>
    public PaneReference Reference { get; }

    /// <summary>
    /// Gets the name of the contract the pane is over.
    /// </summary>
    public string Contract { get; }

    internal string? WrittenContract { get; }

    internal RecordedPart? RootPart { get; private set; }

    internal ChoicesBuilder? RecordedChoices { get; private set; }

    internal List<KeyValuePair<string, TokenValue>> Tokens { get; } = [];

    internal List<StyleBuilder> RecordedStyles { get; } = [];

    internal List<RecordedPattern> Patterns { get; } = [];

    internal ImmutableDictionary<string, DesignAsset> RecordedAssets { get; private set; } = ImmutableDictionary<string, DesignAsset>.Empty;

    internal List<KeyValuePair<string, object>> Frame { get; } = [];

    internal List<MenuBuilder> RecordedMenus { get; } = [];

    /// <summary>
    /// Sets the pane's root part.
    /// </summary>
    public PaneBuilder Root(PartBuilder root)
    {
        RootPart = root.Recorded;
        return this;
    }

    /// <summary>
    /// Sets the pane's own choices, read as <c>choice:&lt;name&gt;</c> and set by <c>pane:choose:&lt;name&gt;:&lt;word&gt;</c>.
    /// </summary>
    public PaneBuilder Choices(ChoicesBuilder choices)
    {
        RecordedChoices = choices;
        return this;
    }

    /// <summary>
    /// Adds menus the pane's parts open by naming <c>menu:&lt;name&gt;</c>, which go into the theme's set with the pane.
    /// </summary>
    /// <remarks>Only a replacement in a theme carries menus; the client ignores those of a pane over the plugin's own contract, with a finding.</remarks>
    public PaneBuilder Menus(params MenuBuilder[] menus)
    {
        RecordedMenus.AddRange(menus);
        return this;
    }

    /// <summary>
    /// Adds a token to the pane's table, which its parts name in place of a colour, a length, a number or a face.
    /// </summary>
    /// <param name="value">A colour, a length with its unit, a number or a font name, as written; never another token's name.</param>
    public PaneBuilder Token(string name, TokenValue value)
    {
        Tokens.Add(new(name, value));
        return this;
    }

    /// <summary>
    /// Adds a token written as text: a colour, a length with its unit, or a font name.
    /// </summary>
    public PaneBuilder Token(string name, string written) => Token(name, new TokenValue.Text(written));

    /// <summary>
    /// Adds a token that is a number.
    /// </summary>
    public PaneBuilder Token(string name, double number) => Token(name, new TokenValue.Number(number));

    /// <summary>
    /// Adds named styles the pane's parts apply.
    /// </summary>
    public PaneBuilder Styles(params StyleBuilder[] styles)
    {
        RecordedStyles.AddRange(styles);
        return this;
    }

    /// <summary>
    /// Adds a pattern: a tile of rows, a character per pixel, where a character with no colour is transparent.
    /// </summary>
    /// <param name="scale">True scales the tile by the whole number nearest the window's scale.</param>
    public PaneBuilder Pattern(string name, IReadOnlyList<string> rows, IReadOnlyDictionary<char, PartValue<RgbaColor>> colours, bool scale = false)
    {
        Patterns.Add(new RecordedPattern.Tile(name, [.. rows], [.. colours], scale));
        return this;
    }

    /// <summary>
    /// Adds a hatch pattern of lines.
    /// </summary>
    /// <param name="angle">45, 135, 0 or 90.</param>
    /// <param name="fore">The lines' colour, where unset is transparent, as <paramref name="back"/> is.</param>
    public PaneBuilder Hatch(
        string name, int period, int width, int angle = 45, PartValue<RgbaColor>? fore = null, PartValue<RgbaColor>? back = null)
    {
        Patterns.Add(new RecordedPattern.Hatch(name, period, width, angle, fore, back));
        return this;
    }

    /// <summary>
    /// Adds a stipple pattern of dots.
    /// </summary>
    /// <param name="fore">The dots' colour, where unset is transparent, as <paramref name="back"/> is.</param>
    public PaneBuilder Stipple(string name, int period, PartValue<RgbaColor>? fore = null, PartValue<RgbaColor>? back = null)
    {
        Patterns.Add(new RecordedPattern.Stipple(name, period, fore, back));
        return this;
    }

    /// <summary>
    /// Sets the images the pane's parts name, by their paths under <c>assets/</c>.
    /// </summary>
    /// <remarks>The client checks and decodes each one; the limits on images count in this pane alone.</remarks>
    public PaneBuilder Assets(ImmutableDictionary<string, DesignAsset> assets)
    {
        RecordedAssets = assets;
        return this;
    }

    /// <summary>
    /// Sets the kind of frame.
    /// </summary>
    public PaneBuilder Kind(FrameKind kind) => SetFrame("kind", kind);

    /// <summary>
    /// Sets the edge a docked pane takes.
    /// </summary>
    public PaneBuilder Edge(FrameEdge edge) => SetFrame("edge", edge);

    /// <summary>
    /// Sets whether the side bars run past a docked top or bottom pane, so that it sits between them.
    /// </summary>
    /// <remarks>
    /// Set it on a top or bottom pane. <see cref="FrameCorner.Across"/>, the default, spans the window's full width, so the
    /// left and right bars end against it. <see cref="FrameCorner.Sides"/> sits between the left and right bars, which run
    /// to the window's top or foot. A left or right pane ignores it.
    /// </remarks>
    public PaneBuilder Corner(FrameCorner corner) => SetFrame("corner", corner);

    /// <summary>
    /// Sets the window's width, where <c>fill</c> is refused and the contract's default is used.
    /// </summary>
    public PaneBuilder Width(PartSize width) => SetFrame("width", width);

    /// <summary>
    /// Sets the window's height, where <c>fill</c> is refused and the contract's default is used.
    /// </summary>
    public PaneBuilder Height(PartSize height) => SetFrame("height", height);

    /// <summary>
    /// Sets the window's least width.
    /// </summary>
    public PaneBuilder MinWidth(Length length) => SetFrame("minWidth", length);

    /// <summary>
    /// Sets the window's least height.
    /// </summary>
    public PaneBuilder MinHeight(Length length) => SetFrame("minHeight", length);

    /// <summary>
    /// Sets the window's greatest width.
    /// </summary>
    public PaneBuilder MaxWidth(Length length) => SetFrame("maxWidth", length);

    /// <summary>
    /// Sets the window's greatest height.
    /// </summary>
    public PaneBuilder MaxHeight(Length length) => SetFrame("maxHeight", length);

    /// <summary>
    /// Sets how the controller may resize the window.
    /// </summary>
    public PaneBuilder Resize(FrameResize resize) => SetFrame("resize", resize);

    /// <summary>
    /// Sets the width of the band on each side that resizes the window.
    /// </summary>
    public PaneBuilder ResizeBorder(Edges edges) => SetFrame("resizeBorder", edges);

    /// <summary>
    /// Sets the parts that move the window when dragged, by their ids.
    /// </summary>
    public PaneBuilder Drag(params string[] partIds) => SetFrame("drag", partIds.ToArray());

    /// <summary>
    /// Sets the stacking band the window sits in.
    /// </summary>
    public PaneBuilder Layer(FrameLayer layer) => SetFrame("layer", layer);

    /// <summary>
    /// Sets whether the window's background is transparent.
    /// </summary>
    public PaneBuilder Transparent(bool transparent) => SetFrame("transparent", transparent);

    /// <summary>
    /// Sets the backdrop behind a transparent window.
    /// </summary>
    public PaneBuilder Backdrop(FrameBackdrop backdrop) => SetFrame("backdrop", backdrop);

    /// <summary>
    /// Sets the window's opacity, from 0 to 1.
    /// </summary>
    public PaneBuilder Opacity(double opacity) => SetFrame("opacity", opacity);

    /// <summary>
    /// Sets where the window opens the first time.
    /// </summary>
    public PaneBuilder Place(FramePlace place) => SetFrame("place", place);

    /// <summary>
    /// Sets what closes the window.
    /// </summary>
    public PaneBuilder CloseOn(FrameCloseOn closeOn) => SetFrame("closeOn", closeOn);

    /// <summary>
    /// Sets when the window opens.
    /// </summary>
    public PaneBuilder Open(FrameOpen open) => SetFrame("open", open);

    /// <summary>
    /// Sets the window's chrome.
    /// </summary>
    public PaneBuilder Chrome(FrameChrome chrome) => SetFrame("chrome", chrome);

    /// <summary>
    /// Writes the pane's submission as the client reads it, one line of compact JSON, the form DesignShot's <c>draw --wire</c> reads.
    /// </summary>
    /// <remarks>For a plugin's tests: the images the pane names are not written, as DesignShot reads its own.</remarks>
    public void WriteSubmission(TextWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.Write(Encoding.UTF8.GetString(WritePaneSubmission.Write(this)));
        writer.Write('\n');
    }

    // The pane as the client's reader replays it, with each image's bytes by the asset path it is given under.
    internal PaneRecording Record()
        => new(WritePaneSubmission.Write(this), RecordedAssets.ToDictionary(asset => asset.Key, asset => asset.Value.Bytes, StringComparer.Ordinal));

    private PaneBuilder SetFrame(string name, object value)
    {
        Frame.Add(new(name, value));
        return this;
    }
}

// A pattern as the pane's builder was given it.
internal abstract record RecordedPattern(string Name)
{
    public sealed record Tile(string Name, IReadOnlyList<string> Rows, IReadOnlyList<KeyValuePair<char, PartValue<RgbaColor>>> Colours, bool Scale)
        : RecordedPattern(Name);

    public sealed record Hatch(string Name, int Period, int Width, int Angle, PartValue<RgbaColor>? Fore, PartValue<RgbaColor>? Back)
        : RecordedPattern(Name);

    public sealed record Stipple(string Name, int Period, PartValue<RgbaColor>? Fore, PartValue<RgbaColor>? Back)
        : RecordedPattern(Name);
}
