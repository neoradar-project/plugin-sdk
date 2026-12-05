using System;
using System.Collections.Generic;
using System.Linq;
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
        : base("scroll", id, isStateBlock: false)
    {
    }

    private ScrollBuilder()
        : base("scroll", null, isStateBlock: true)
    {
    }

    /// <summary>
    /// Sets the child that scrolls.
    /// </summary>
    public ScrollBuilder Children(PartBuilder child) => Hold("children", child);

    /// <summary>
    /// Sets the scroll bar, where a part left out keeps the Default theme's whole and a thumb with no minimum length keeps 16.
    /// </summary>
    /// <param name="track">Box values, states and named styles, as <paramref name="thumb"/> and <paramref name="arrows"/> take.</param>
    public ScrollBuilder Bar(
        PartValue<Length>? width = null,
        PartValue<bool>? outside = null,
        PartValue<bool>? autoHide = null,
        StyleBuilder? track = null,
        StyleBuilder? thumb = null,
        PartValue<Length>? thumbMinLength = null,
        StyleBuilder? arrows = null)
        => Record("bar", new RecordedScrollBar(width, outside, autoHide, track?.Recorded, thumb?.Recorded, thumbMinLength, arrows?.Recorded));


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
