using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a scroll: one child that scrolls inside the part.
/// </summary>
public sealed class ScrollBuilder : PartBuilder<ScrollBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public ScrollBuilder(string? id = null)
        : base("scroll", id)
    {
    }

    private ScrollBuilder()
        : base("scroll", null)
    {
    }

    /// <summary>
    /// Sets the child that scrolls.
    /// </summary>
    public ScrollBuilder Children(PartBuilder child) => Hold("children", child);

    /// <summary>
    /// Sets the scroll bar, where a part left out keeps the Default theme's whole, a thumb with no minimum length keeps 16 and an
    /// arrow with no length is as long as the bar is wide.
    /// </summary>
    /// <param name="track">Box values, states and named styles, as <paramref name="thumb"/> and <paramref name="arrows"/> take.</param>
    /// <param name="arrowLength">Each arrow's length along the bar, apart from the bar's width.</param>
    /// <param name="arrowGlyphColor">The colour of each arrow's triangle; unset, the theme's ScrollBar.Arrow.</param>
    /// <param name="arrowGlyphWidth">The width of each arrow's triangle across the bar; unset, 8.</param>
    /// <param name="arrowGlyphLength">The length of each arrow's triangle along the bar, base to point; unset, 4. Either glyph size set
    /// centres the triangle exactly, off whole pixels in an odd-sized arrow.</param>
    /// <param name="arrowGlyphIdleColor">The triangle's colour while the bar has nothing to scroll; unset, <paramref name="arrowGlyphColor"/>.</param>
    /// <param name="showsIdle">Draws the bar while it has nothing to scroll, its thumb filling its track; unset, only while it scrolls.</param>
    public ScrollBuilder Bar(
        PartValue<Length>? width = null,
        PartValue<bool>? outside = null,
        PartValue<bool>? autoHide = null,
        StyleBuilder? track = null,
        StyleBuilder? thumb = null,
        PartValue<Length>? thumbMinLength = null,
        StyleBuilder? arrows = null,
        PartValue<Length>? arrowLength = null,
        PartValue<RgbaColor>? arrowGlyphColor = null,
        PartValue<Length>? arrowGlyphWidth = null,
        PartValue<Length>? arrowGlyphLength = null,
        PartValue<RgbaColor>? arrowGlyphIdleColor = null,
        PartValue<bool>? showsIdle = null)
        => Record("bar", new RecordedScrollBar(
            width, outside, autoHide, track?.Recorded, thumb?.Recorded, thumbMinLength, arrows?.Recorded, arrowLength,
            arrowGlyphColor, arrowGlyphWidth, arrowGlyphLength, arrowGlyphIdleColor, showsIdle));

    private protected override ScrollBuilder NewStateBlock() => new();

    /// <summary>
    /// Sets the <c>axis</c> property.
    /// </summary>
    public ScrollBuilder Axis(ScrollAxis value) => Set(DesignVocabulary.Scroll.Axis, new PartValue<ScrollAxis>.Fixed(value));

    /// <summary>
    /// Sets the <c>axis</c> property.
    /// </summary>
    public ScrollBuilder Axis(PartValue<ScrollAxis> value) => Set(DesignVocabulary.Scroll.Axis, value);

    /// <summary>
    /// Sets the <c>axis</c> property as a design writes it.
    /// </summary>
    public ScrollBuilder Axis(string authored) => Set(DesignVocabulary.Scroll.Axis, PartValue<ScrollAxis>.Of(authored));

    /// <summary>
    /// Sets the <c>wheelStep</c> property.
    /// </summary>
    public ScrollBuilder WheelStep(Length value) => Set(DesignVocabulary.Scroll.WheelStep, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>wheelStep</c> property.
    /// </summary>
    public ScrollBuilder WheelStep(PartValue<Length> value) => Set(DesignVocabulary.Scroll.WheelStep, value);

    /// <summary>
    /// Sets the <c>wheelStep</c> property as a design writes it.
    /// </summary>
    public ScrollBuilder WheelStep(string authored) => Set(DesignVocabulary.Scroll.WheelStep, PartValue<Length>.Of(authored));
}
