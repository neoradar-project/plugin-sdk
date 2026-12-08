using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Provides the rows of the design vocabulary a builder sets, by the names a design writes.
/// </summary>
/// <remarks>A row of another block set on a part is ignored by the client, with a finding.</remarks>
public static class DesignVocabulary
{
    /// <summary>
    /// Provides the properties of every block.
    /// </summary>
    public static class Common
    {
        /// <summary>
        /// Gets the <c>width</c> property.
        /// </summary>
        public static ValueProperty<PartSize> Width { get; } = new("width");

        /// <summary>
        /// Gets the <c>height</c> property.
        /// </summary>
        public static ValueProperty<PartSize> Height { get; } = new("height");

        /// <summary>
        /// Gets the <c>minWidth</c> property.
        /// </summary>
        public static ValueProperty<Length> MinWidth { get; } = new("minWidth");

        /// <summary>
        /// Gets the <c>minHeight</c> property.
        /// </summary>
        public static ValueProperty<Length> MinHeight { get; } = new("minHeight");

        /// <summary>
        /// Gets the <c>maxWidth</c> property.
        /// </summary>
        public static ValueProperty<Length> MaxWidth { get; } = new("maxWidth");

        /// <summary>
        /// Gets the <c>maxHeight</c> property.
        /// </summary>
        public static ValueProperty<Length> MaxHeight { get; } = new("maxHeight");

        /// <summary>
        /// Gets the <c>x</c> property.
        /// </summary>
        public static ValueProperty<Length> X { get; } = new("x");

        /// <summary>
        /// Gets the <c>y</c> property.
        /// </summary>
        public static ValueProperty<Length> Y { get; } = new("y");

        /// <summary>
        /// Gets the <c>right</c> property.
        /// </summary>
        public static ValueProperty<Length> Right { get; } = new("right");

        /// <summary>
        /// Gets the <c>bottom</c> property.
        /// </summary>
        public static ValueProperty<Length> Bottom { get; } = new("bottom");

        /// <summary>
        /// Gets the <c>margin</c> property.
        /// </summary>
        public static ValueProperty<Edges> Margin { get; } = new("margin");

        /// <summary>
        /// Gets the <c>align</c> property.
        /// </summary>
        public static ValueProperty<PartAlign> Align { get; } = new("align");

        /// <summary>
        /// Gets the <c>valign</c> property.
        /// </summary>
        public static ValueProperty<PartAlign> Valign { get; } = new("valign");

        /// <summary>
        /// Gets the <c>row</c> property.
        /// </summary>
        public static ValueProperty<int> Row { get; } = new("row");

        /// <summary>
        /// Gets the <c>column</c> property.
        /// </summary>
        public static ValueProperty<int> Column { get; } = new("column");

        /// <summary>
        /// Gets the <c>rowSpan</c> property.
        /// </summary>
        public static ValueProperty<int> RowSpan { get; } = new("rowSpan");

        /// <summary>
        /// Gets the <c>columnSpan</c> property.
        /// </summary>
        public static ValueProperty<int> ColumnSpan { get; } = new("columnSpan");

        /// <summary>
        /// Gets the <c>dock</c> property.
        /// </summary>
        public static ValueProperty<DockSide> Dock { get; } = new("dock");

        /// <summary>
        /// Gets the <c>layer</c> property.
        /// </summary>
        public static ValueProperty<int> Layer { get; } = new("layer");

        /// <summary>
        /// Gets the <c>visible</c> property.
        /// </summary>
        public static ValueProperty<bool> Visible { get; } = new("visible");

        /// <summary>
        /// Gets the <c>opacity</c> property.
        /// </summary>
        public static ValueProperty<double> Opacity { get; } = new("opacity");

        /// <summary>
        /// Gets the <c>clip</c> property.
        /// </summary>
        public static ValueProperty<bool> Clip { get; } = new("clip");

        /// <summary>
        /// Gets the <c>corners</c> property.
        /// </summary>
        public static ValueProperty<Corners> Corners { get; } = new("corners");

        /// <summary>
        /// Gets the <c>padding</c> property.
        /// </summary>
        public static ValueProperty<Edges> Padding { get; } = new("padding");

        /// <summary>
        /// Gets the <c>cursor</c> property.
        /// </summary>
        public static ValueProperty<PartCursor> Cursor { get; } = new("cursor");

        /// <summary>
        /// Gets the <c>tabIndex</c> property.
        /// </summary>
        public static ValueProperty<int> TabIndex { get; } = new("tabIndex");

        /// <summary>
        /// Gets the <c>blink</c> property.
        /// </summary>
        public static ValueProperty<bool> Blink { get; } = new("blink");

        /// <summary>
        /// Gets the <c>yield</c> property.
        /// </summary>
        public static ValueProperty<int> Yield { get; } = new("yield");

        /// <summary>
        /// Gets the <c>hit</c> property.
        /// </summary>
        public static ValueProperty<PartHit> Hit { get; } = new("hit");

        /// <summary>
        /// Gets the <c>focusable</c> property.
        /// </summary>
        public static ValueProperty<bool> Focusable { get; } = new("focusable");

        /// <summary>
        /// Gets the <c>dragsWindow</c> property: a left press that moves past the platform's drag distance drags the window the
        /// part is in and runs no event, while one released without moving clicks the part.
        /// </summary>
        public static ValueProperty<bool> DragsWindow { get; } = new("dragsWindow");

        /// <summary>
        /// Gets the <c>name</c> property.
        /// </summary>
        public static ValueProperty<string> Name { get; } = new("name");
    }

    /// <summary>
    /// Provides the properties of a text.
    /// </summary>
    public static class Text
    {
        /// <summary>
        /// Gets the <c>content</c> property.
        /// </summary>
        public static ValueProperty<string> Content { get; } = new("content", "text");

        /// <summary>
        /// Gets the <c>placeholder</c> property.
        /// </summary>
        public static ValueProperty<string> Placeholder { get; } = new("placeholder", "text");

        /// <summary>
        /// Gets the <c>color</c> property.
        /// </summary>
        public static ValueProperty<RgbaColor> Color { get; } = new("color", "text");

        /// <summary>
        /// Gets the <c>font</c> property.
        /// </summary>
        public static ValueProperty<string> Font { get; } = new("font", "text");

        /// <summary>
        /// Gets the <c>size</c> property.
        /// </summary>
        public static ValueProperty<double> Size { get; } = new("size", "text");

        /// <summary>
        /// Gets the <c>weight</c> property.
        /// </summary>
        public static ValueProperty<TextWeight> Weight { get; } = new("weight", "text");

        /// <summary>
        /// Gets the <c>case</c> property.
        /// </summary>
        public static ValueProperty<TextCase> Case { get; } = new("case", "text");

        /// <summary>
        /// Gets the <c>spacing</c> property.
        /// </summary>
        public static ValueProperty<TextSpacing> Spacing { get; } = new("spacing", "text");

        /// <summary>
        /// Gets the <c>lineHeight</c> property.
        /// </summary>
        public static ValueProperty<TextLineHeight> LineHeight { get; } = new("lineHeight", "text");

        /// <summary>
        /// Gets the <c>textAlign</c> property.
        /// </summary>
        public static ValueProperty<TextAlign> TextAlign { get; } = new("textAlign", "text");

        /// <summary>
        /// Gets the <c>baseline</c> property.
        /// </summary>
        public static ValueProperty<TextBaseline> Baseline { get; } = new("baseline", "text");

        /// <summary>
        /// Gets the <c>alignBy</c> property.
        /// </summary>
        public static ValueProperty<TextAlignBy> AlignBy { get; } = new("alignBy", "text");

        /// <summary>
        /// Gets the <c>snap</c> property.
        /// </summary>
        public static ValueProperty<TextSnap> Snap { get; } = new("snap", "text");

        /// <summary>
        /// Gets the <c>wrap</c> property.
        /// </summary>
        public static ValueProperty<TextWrap> Wrap { get; } = new("wrap", "text");

        /// <summary>
        /// Gets the <c>trim</c> property.
        /// </summary>
        public static ValueProperty<TextTrim> Trim { get; } = new("trim", "text");

        /// <summary>
        /// Gets the <c>maxLines</c> property.
        /// </summary>
        public static ValueProperty<int> MaxLines { get; } = new("maxLines", "text");

        /// <summary>
        /// Gets the <c>smoothing</c> property.
        /// </summary>
        public static ValueProperty<TextSmoothing> Smoothing { get; } = new("smoothing", "text");

        /// <summary>
        /// Gets the <c>selectable</c> property.
        /// </summary>
        public static ValueProperty<bool> Selectable { get; } = new("selectable", "text");

        /// <summary>
        /// Gets the <c>links</c> property: web addresses in the text draw in <see cref="LinkColor"/>, show a hand and an underline
        /// under the pointer, and open in the browser on a left click, which runs no click of the part or its row.
        /// </summary>
        public static ValueProperty<bool> Links { get; } = new("links", "text");

        /// <summary>
        /// Gets the <c>linkColor</c> property: the colour a link draws in; unset, the theme's link colour.
        /// </summary>
        public static ValueProperty<RgbaColor> LinkColor { get; } = new("linkColor", "text");
    }

    /// <summary>
    /// Provides the properties of an image.
    /// </summary>
    public static class Image
    {
        /// <summary>
        /// Gets the <c>source</c> property.
        /// </summary>
        public static ValueProperty<ImageSource> Source { get; } = new("source", "image");

        /// <summary>
        /// Gets the <c>color</c> property.
        /// </summary>
        public static ValueProperty<RgbaColor> Color { get; } = new("color", "image");

        /// <summary>
        /// Gets the <c>fit</c> property.
        /// </summary>
        public static ValueProperty<ImageFit> Fit { get; } = new("fit", "image");

        /// <summary>
        /// Gets the <c>sampling</c> property.
        /// </summary>
        public static ValueProperty<ImageSampling> Sampling { get; } = new("sampling", "image");

        /// <summary>
        /// Gets the <c>edges</c> property.
        /// </summary>
        public static ValueProperty<EdgeSmoothing> Edges { get; } = new("edges", "image");
    }

    /// <summary>
    /// Provides the properties of a shape.
    /// </summary>
    public static class Shape
    {
        /// <summary>
        /// Gets the <c>figure</c> property.
        /// </summary>
        public static ValueProperty<ShapeFigure> Figure { get; } = new("figure", "shape");

        /// <summary>
        /// Gets the <c>stroke</c> property.
        /// </summary>
        public static ValueProperty<RgbaColor> Stroke { get; } = new("stroke", "shape");

        /// <summary>
        /// Gets the <c>strokeWidth</c> property.
        /// </summary>
        public static ValueProperty<Length> StrokeWidth { get; } = new("strokeWidth", "shape");

        /// <summary>
        /// Gets the <c>cap</c> property.
        /// </summary>
        public static ValueProperty<StrokeCap> Cap { get; } = new("cap", "shape");

        /// <summary>
        /// Gets the <c>join</c> property.
        /// </summary>
        public static ValueProperty<StrokeJoin> Join { get; } = new("join", "shape");

        /// <summary>
        /// Gets the <c>edges</c> property.
        /// </summary>
        public static ValueProperty<EdgeSmoothing> Edges { get; } = new("edges", "shape");
    }

    /// <summary>
    /// Provides the properties of a repeat.
    /// </summary>
    public static class Repeat
    {
        /// <summary>
        /// Gets the <c>direction</c> property.
        /// </summary>
        public static ValueProperty<RepeatDirection> Direction { get; } = new("direction", "repeat");

        /// <summary>
        /// Gets the <c>groupBy</c> property.
        /// </summary>
        public static ValueProperty<string> GroupBy { get; } = new("groupBy", "repeat");
    }

    /// <summary>
    /// Provides the properties of a scroll.
    /// </summary>
    public static class Scroll
    {
        /// <summary>
        /// Gets the <c>axis</c> property.
        /// </summary>
        public static ValueProperty<ScrollAxis> Axis { get; } = new("axis", "scroll");

        /// <summary>
        /// Gets the <c>wheelStep</c> property.
        /// </summary>
        public static ValueProperty<Length> WheelStep { get; } = new("wheelStep", "scroll");
    }

    /// <summary>
    /// Provides the properties of an input.
    /// </summary>
    public static class Input
    {
        /// <summary>
        /// Gets the <c>field</c> property.
        /// </summary>
        public static ValueProperty<string> Field { get; } = new("field", "input");

        /// <summary>
        /// Gets the <c>commit</c> property.
        /// </summary>
        public static ValueProperty<InputCommit> Commit { get; } = new("commit", "input");

        /// <summary>
        /// Gets the <c>placeholder</c> property.
        /// </summary>
        public static ValueProperty<string> Placeholder { get; } = new("placeholder", "input");
    }

    /// <summary>
    /// Provides the built-in states a part may be in.
    /// </summary>
    public static class States
    {
        /// <summary>
        /// Gets the <c>active</c> state.
        /// </summary>
        public static DesignState Active { get; } = new("active", 1);

        /// <summary>
        /// Gets the <c>selected</c> state.
        /// </summary>
        public static DesignState Selected { get; } = new("selected", 1);

        /// <summary>
        /// Gets the <c>open</c> state.
        /// </summary>
        public static DesignState Open { get; } = new("open", 1);

        /// <summary>
        /// Gets the <c>focused</c> state.
        /// </summary>
        public static DesignState Focused { get; } = new("focused", 1);

        /// <summary>
        /// Gets the <c>alerting</c> state.
        /// </summary>
        public static DesignState Alerting { get; } = new("alerting", 1);

        /// <summary>
        /// Gets the <c>blinking</c> state.
        /// </summary>
        public static DesignState Blinking { get; } = new("blinking", 1);

        /// <summary>
        /// Gets the <c>compact</c> state.
        /// </summary>
        public static DesignState Compact { get; } = new("compact", 1);

        /// <summary>
        /// Gets the <c>stale</c> state.
        /// </summary>
        public static DesignState Stale { get; } = new("stale", 1);

        /// <summary>
        /// Gets the <c>refused</c> state.
        /// </summary>
        public static DesignState Refused { get; } = new("refused", 1);

        /// <summary>
        /// Gets the <c>loading</c> state.
        /// </summary>
        public static DesignState Loading { get; } = new("loading", 1);

        /// <summary>
        /// Gets the <c>failed</c> state.
        /// </summary>
        public static DesignState Failed { get; } = new("failed", 1);

        /// <summary>
        /// Gets the <c>unavailable</c> state.
        /// </summary>
        public static DesignState Unavailable { get; } = new("unavailable", 1);

        /// <summary>
        /// Gets the <c>editing</c> state.
        /// </summary>
        public static DesignState Editing { get; } = new("editing", 1);

        /// <summary>
        /// Gets the <c>hover</c> state.
        /// </summary>
        public static DesignState Hover { get; } = new("hover", 2);

        /// <summary>
        /// Gets the <c>pressed</c> state.
        /// </summary>
        public static DesignState Pressed { get; } = new("pressed", 3);

        /// <summary>
        /// Gets the <c>disabled</c> state.
        /// </summary>
        public static DesignState Disabled { get; } = new("disabled", 4);
    }

    /// <summary>
    /// Provides the events a part may name an action for, besides a key's.
    /// </summary>
    public static class Events
    {
        /// <summary>
        /// Gets the <c>leftClick</c> event.
        /// </summary>
        public static DesignEvent LeftClick { get; } = new DesignEvent.Named("leftClick");

        /// <summary>
        /// Gets the <c>rightClick</c> event.
        /// </summary>
        public static DesignEvent RightClick { get; } = new DesignEvent.Named("rightClick");

        /// <summary>
        /// Gets the <c>middleClick</c> event.
        /// </summary>
        public static DesignEvent MiddleClick { get; } = new DesignEvent.Named("middleClick");

        /// <summary>
        /// Gets the <c>doubleClick</c> event.
        /// </summary>
        public static DesignEvent DoubleClick { get; } = new DesignEvent.Named("doubleClick");

        /// <summary>
        /// Gets the <c>hold</c> event.
        /// </summary>
        public static DesignEvent Hold { get; } = new DesignEvent.Named("hold");

        /// <summary>
        /// Gets the <c>leftDrag</c> event.
        /// </summary>
        public static DesignEvent LeftDrag { get; } = new DesignEvent.Named("leftDrag");

        /// <summary>
        /// Gets the <c>wheelUp</c> event.
        /// </summary>
        public static DesignEvent WheelUp { get; } = new DesignEvent.Named("wheelUp");

        /// <summary>
        /// Gets the <c>wheelDown</c> event.
        /// </summary>
        public static DesignEvent WheelDown { get; } = new DesignEvent.Named("wheelDown");

        /// <summary>
        /// Gets the <c>hoverEnter</c> event.
        /// </summary>
        public static DesignEvent HoverEnter { get; } = new DesignEvent.Named("hoverEnter");

        /// <summary>
        /// Gets the <c>hoverLeave</c> event.
        /// </summary>
        public static DesignEvent HoverLeave { get; } = new DesignEvent.Named("hoverLeave");

        /// <summary>
        /// Gets the <c>focusEnter</c> event.
        /// </summary>
        public static DesignEvent FocusEnter { get; } = new DesignEvent.Named("focusEnter");

        /// <summary>
        /// Gets the <c>focusLeave</c> event.
        /// </summary>
        public static DesignEvent FocusLeave { get; } = new DesignEvent.Named("focusLeave");
    }
}
