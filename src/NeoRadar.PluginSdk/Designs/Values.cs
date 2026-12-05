namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents the units a length is measured in.
/// </summary>
public enum LengthUnit
{
    /// <summary>Device-independent pixels.</summary>
    Dip,

    /// <summary>Whole device pixels, written <c>"&lt;n&gt;px"</c>.</summary>
    DevicePixel,

    /// <summary>The advance of the digit zero in a text's own face, size and spacing, written <c>"&lt;n&gt;ch"</c>.</summary>
    /// <remarks>On any other part, and on a frame, in Inter 11 with no extra spacing.</remarks>
    ZeroAdvance,
}

/// <summary>
/// Represents a length with its unit.
/// </summary>
/// <param name="Value">The number of units, which may be negative where the property allows.</param>
/// <param name="Unit">The unit, DIP unless given.</param>
public readonly record struct Length(double Value, LengthUnit Unit = LengthUnit.Dip)
{
    /// <summary>
    /// Converts a number of DIP to a length.
    /// </summary>
    public static implicit operator Length(double dip) => new(dip);
}

/// <summary>
/// Represents how wide or tall a part, a grid track or a frame is asked to be.
/// </summary>
public abstract record PartSize
{
    private PartSize()
    {
    }

    /// <summary>
    /// Converts a number of DIP to an exact size.
    /// </summary>
    public static implicit operator PartSize(double dip) => new Exact(new Length(dip));

    /// <summary>
    /// Represents an exact length.
    /// </summary>
    public sealed record Exact(Length Length) : PartSize;

    /// <summary>
    /// Represents the size of the part's content.
    /// </summary>
    public sealed record Fit : PartSize;

    /// <summary>
    /// Represents a share of the room the parent has spare.
    /// </summary>
    /// <param name="Weight">1 to 100: its share of the spare room.</param>
    public sealed record Fill(int Weight = 1) : PartSize;
}

/// <summary>
/// Represents one measure for each side, in DIP.
/// </summary>
public readonly record struct Edges(double Top, double Right, double Bottom, double Left)
{
    /// <summary>
    /// Converts one measure to the same on every side.
    /// </summary>
    public static implicit operator Edges(double all) => new(all, all, all, all);
}

/// <summary>
/// Represents one radius for each corner, in DIP.
/// </summary>
public readonly record struct Corners(double TopLeft, double TopRight, double BottomRight, double BottomLeft)
{
    /// <summary>
    /// Converts one radius to the same at every corner.
    /// </summary>
    public static implicit operator Corners(double all) => new(all, all, all, all);
}

/// <summary>
/// Represents what places a text's baseline.
/// </summary>
public abstract record TextBaseline
{
    private TextBaseline()
    {
    }

    /// <summary>
    /// Represents the baseline the text's alignment gives.
    /// </summary>
    public sealed record Auto : TextBaseline;

    /// <summary>
    /// Represents a baseline at a set distance below the part's top.
    /// </summary>
    public sealed record FromTop(Length Length) : TextBaseline;
}

/// <summary>
/// Represents the height of a line of text.
/// </summary>
public abstract record TextLineHeight
{
    private TextLineHeight()
    {
    }

    /// <summary>
    /// Represents the face's own line height.
    /// </summary>
    public sealed record Natural : TextLineHeight;

    /// <summary>
    /// Represents a set line height.
    /// </summary>
    public sealed record Exact(Length Length) : TextLineHeight;
}

/// <summary>
/// Represents the room between a text's glyphs.
/// </summary>
public abstract record TextSpacing
{
    private TextSpacing()
    {
    }

    /// <summary>
    /// Represents extra room for each glyph.
    /// </summary>
    /// <param name="Dip">The extra room, in DIP.</param>
    public sealed record Extra(double Dip) : TextSpacing;

    /// <summary>
    /// Represents every glyph's advance rounded to whole device pixels.
    /// </summary>
    public sealed record Grid : TextSpacing;
}

/// <summary>
/// Represents where an image block's image comes from.
/// </summary>
public abstract record ImageSource
{
    private ImageSource()
    {
    }

    /// <summary>
    /// Represents an image the pane hands over with <see cref="PaneBuilder.Assets"/>.
    /// </summary>
    /// <param name="Path">The image's path under <c>assets/</c>.</param>
    public sealed record Asset(string Path) : ImageSource;

    /// <summary>
    /// Represents one of the client's built-in icons.
    /// </summary>
    public sealed record Icon(string Name) : ImageSource;
}

/// <summary>
/// Represents the area of a part that takes input.
/// </summary>
public abstract record PartHit
{
    private PartHit()
    {
    }

    /// <summary>
    /// Represents the part's whole box.
    /// </summary>
    public sealed record Box : PartHit;

    /// <summary>
    /// Represents no area, so input passes through the part.
    /// </summary>
    public sealed record None : PartHit;

    /// <summary>
    /// Represents the part's box moved in on each side.
    /// </summary>
    /// <param name="Edges">How far inside the part's box, where negative reaches outside it.</param>
    public sealed record Inset(Edges Edges) : PartHit;
}

/// <summary>
/// Represents where a window opens the first time, moved by an offset that may be negative.
/// </summary>
public sealed record FramePlace(FramePlaceAt At, Length OffsetX = default, Length OffsetY = default);

/// <summary>
/// Represents the place a window opens at before its offset.
/// </summary>
public abstract record FramePlaceAt
{
    private FramePlaceAt()
    {
    }

    /// <summary>
    /// Represents the place the controller last left it.
    /// </summary>
    public sealed record Saved : FramePlaceAt;

    /// <summary>
    /// Represents the pointer.
    /// </summary>
    public sealed record Pointer : FramePlaceAt;

    /// <summary>
    /// Represents under the part with an id.
    /// </summary>
    public sealed record UnderPart(string PartId) : FramePlaceAt;

    /// <summary>
    /// Represents under the part that opened the pane, a contract's default only, which no design writes.
    /// </summary>
    public sealed record UnderOpener : FramePlaceAt;

    /// <summary>
    /// Represents a corner of the working area of the screen the pane's radar window is on.
    /// </summary>
    public sealed record Corner(ScreenCorner Of) : FramePlaceAt;
}

/// <summary>
/// Represents what a part may name an action for.
/// </summary>
public abstract record DesignEvent
{
    private DesignEvent()
    {
    }

    /// <summary>
    /// Represents a pointer, focus or wheel event by its name.
    /// </summary>
    public sealed record Named(string Name) : DesignEvent;

    /// <summary>
    /// Represents a key, written after <c>key:</c>.
    /// </summary>
    /// <param name="Key">The key's name as a design writes it.</param>
    public sealed record KeyPress(string Key) : DesignEvent;
}

/// <summary>
/// Represents a built-in state a part may be in.
/// </summary>
/// <param name="Name">The state's name as a design writes it.</param>
/// <param name="Tier">1 to 4: a later tier applies over an earlier, and every author state is tier 0.</param>
public sealed record DesignState(string Name, int Tier);

/// <summary>
/// Represents a token as written, whose meaning is decided by the type of the value that names it.
/// </summary>
public abstract record TokenValue
{
    private TokenValue()
    {
    }

    /// <summary>
    /// Represents a number.
    /// </summary>
    public sealed record Number(double Value) : TokenValue;

    /// <summary>
    /// Represents a colour, a length with a unit, or a font name, never another token's name.
    /// </summary>
    public sealed record Text(string Value) : TokenValue;

    /// <summary>
    /// Represents a colour written as a list of channels.
    /// </summary>
    public sealed record Channels(Rendering.RgbaColor Value) : TokenValue;
}
