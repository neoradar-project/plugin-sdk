using System;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a named style: values, states and events a part applies by naming it, before its own.
/// </summary>
/// <remarks>A style holds the properties of every block; a part ignores, with a finding, a row its block does not have.</remarks>
public sealed class StyleBuilder
{
    /// <summary>
    /// Creates a builder for a style with a name, or several names joined by dots.
    /// </summary>
    public StyleBuilder(string name)
    {
        StyleName = name;
        Recorded = new RecordedPart("style", name);
    }

    private StyleBuilder()
    {
        StyleName = string.Empty;
        Recorded = new RecordedPart("style", null);
    }

    /// <summary>
    /// Gets the style's name.
    /// </summary>
    public string StyleName { get; }

    internal RecordedPart Recorded { get; }

    /// <summary>
    /// Sets any row of the vocabulary.
    /// </summary>
    public StyleBuilder Set<T>(ValueProperty<T> property, WrittenValue<T>? value)
        where T : notnull
    {
        if (value is not null) Recorded.Values.Add(new(property.Name, value));
        return this;
    }

    /// <summary>
    /// Applies named base styles, in the order given, before this style's own values.
    /// </summary>
    public StyleBuilder Style(params string[] names)
    {
        Recorded.Styles.Add([.. names]);
        return this;
    }

    /// <summary>
    /// Declares an author-defined state, which holds while its condition does.
    /// </summary>
    public StyleBuilder State(string name, Condition holdsWhile)
    {
        Recorded.States.Add(new(name, holdsWhile));
        return this;
    }

    /// <summary>
    /// Names the action an event runs.
    /// </summary>
    /// <param name="action">An action reference, as a design writes one.</param>
    public StyleBuilder Event(DesignEvent on, string action)
    {
        Recorded.Events.Add(new(on, action));
        return this;
    }

    /// <summary>
    /// Sets values that hold while a built-in state does; one more <c>When</c> inside makes a pair.
    /// </summary>
    public StyleBuilder When(DesignState state, Action<StyleBuilder> values) => When(new RecordedTest(state, null, null), values);

    /// <summary>
    /// Sets values that hold while one of the part's own states does.
    /// </summary>
    public StyleBuilder When(string authorState, Action<StyleBuilder> values) => When(new RecordedTest(null, authorState, null), values);

    /// <summary>
    /// Sets values that hold while the nearest ancestor with this id is in a built-in state.
    /// </summary>
    public StyleBuilder When(string ancestorId, DesignState state, Action<StyleBuilder> values)
        => When(new RecordedTest(state, null, ancestorId), values);

    /// <summary>
    /// Sets values that hold while the nearest ancestor with this id is in one of its own states.
    /// </summary>
    public StyleBuilder When(string ancestorId, string authorState, Action<StyleBuilder> values)
        => When(new RecordedTest(null, authorState, ancestorId), values);

    /// <summary>
    /// Sets the condition under which a part with the style is drawn and takes room.
    /// </summary>
    public StyleBuilder AppliesWhile(Condition holds) => Record("applyWhen", new RecordedApplies(holds));

    /// <summary>
    /// Sets the layers of paint, the first at the back.
    /// </summary>
    public StyleBuilder Fill(params WrittenPaint[] layers) => Record("fill", new RecordedList([.. layers]));

    /// <summary>
    /// Sets one layer of paint, a colour as a design writes it.
    /// </summary>
    public StyleBuilder Fill(string colour) => Fill(new WrittenPaint.Colour(PartValue<RgbaColor>.Of(colour)));

    /// <summary>
    /// Sets the borders, drawn from the outside in.
    /// </summary>
    public StyleBuilder Border(params WrittenBorder[] layers) => Record("border", new RecordedList([.. layers]));

    /// <summary>
    /// Sets the bevelled edge.
    /// </summary>
    public StyleBuilder Edge(WrittenBevel bevel) => Record("edge", bevel);

    /// <summary>
    /// Sets the shadows.
    /// </summary>
    public StyleBuilder Shadow(params WrittenShadow[] layers) => Record("shadow", new RecordedList([.. layers]));

    /// <summary>
    /// Sets the tooltip's text as a design writes it.
    /// </summary>
    public StyleBuilder Tooltip(string authored) => Record("tooltip", new RecordedTooltipText(PartValue<string>.Of(authored)));

    /// <summary>
    /// Sets a tooltip pane, which must be a <c>tooltip</c> pane by name.
    /// </summary>
    public StyleBuilder Tooltip(PaneReference pane) => Record("tooltip", new RecordedTooltipPane(pane));

    /// <summary>
    /// Places the part against an edge of an earlier sibling.
    /// </summary>
    /// <param name="to">The id of an earlier sibling; the nearest one with it.</param>
    public StyleBuilder Anchor(string to, PartValue<AnchorEdge> edge, PartValue<Length>? offset = null)
        => Record("anchor", new RecordedAnchor(to, edge, offset ?? default(Length)));

    /// <summary>
    /// Sets the area of the part that takes input.
    /// </summary>
    public StyleBuilder Hit(PartHit hit) => Set(DesignVocabulary.Common.Hit, (PartValue<PartHit>)hit);

    /// <summary>
    /// Sets the area of the part that takes input as its box moved in on each side.
    /// </summary>
    public StyleBuilder Hit(PartValue<Edges> inset) => Record("hit", new RecordedHitInset(inset));

    /// <summary>
    /// Sets the same gap between rows and between columns.
    /// </summary>
    public StyleBuilder Gap(Length both) => Gap((PartValue<Length>)both);

    /// <summary>
    /// Sets the same gap between rows and between columns.
    /// </summary>
    public StyleBuilder Gap(PartValue<Length> both) => Record("gap", RecordedGap.Of(both));

    /// <summary>
    /// Sets the gap between rows and the gap between columns.
    /// </summary>
    public StyleBuilder Gap(PartValue<Length> rows, PartValue<Length> columns) => Record("gap", new RecordedGap(rows, columns));

    /// <summary>
    /// Sets a grid's column tracks.
    /// </summary>
    public StyleBuilder Columns(params PartValue<PartSize>[] tracks) => Record("columns", new RecordedList([.. tracks]));

    /// <summary>
    /// Sets a grid's row tracks.
    /// </summary>
    public StyleBuilder Rows(params PartValue<PartSize>[] tracks) => Record("rows", new RecordedList([.. tracks]));

    /// <summary>
    /// Sets the item of a column of the pane's own list, by the column's name as a design writes it.
    /// </summary>
    public StyleBuilder TagItem(string column) => Record("tagItem", new RecordedTagItemColumn(PartValue<string>.Of(column)));

    /// <summary>
    /// Sets spans drawn in order on one baseline.
    /// </summary>
    public StyleBuilder Spans(params WrittenSpan[] spans) => Record("spans", new RecordedList([.. spans]));

    /// <summary>
    /// Sets a shape's points as pairs of x and y in the part's box.
    /// </summary>
    public StyleBuilder Points(params PartValue<double>[] numbers) => Record("points", new RecordedPoints([.. numbers]));

    /// <summary>
    /// Sets a shape's dash lengths.
    /// </summary>
    public StyleBuilder Dash(params PartValue<Length>[] lengths) => Record("dash", new RecordedList([.. lengths]));

    /// <summary>
    /// Sets the paint inside a shape.
    /// </summary>
    public StyleBuilder ShapeFill(WrittenPaint paint) => Record("shapeFill", paint);

    private StyleBuilder Record(string property, object value)
    {
        Recorded.Values.Add(new(property, value));
        return this;
    }

    private StyleBuilder When(RecordedTest test, Action<StyleBuilder> values)
    {
        StyleBuilder block = new();
        values(block);
        Recorded.Blocks.Add(new(test, block.Recorded));
        return this;
    }

    /// <summary>
    /// Sets the <c>width</c> property.
    /// </summary>
    public StyleBuilder Width(PartSize value) => Set(DesignVocabulary.Common.Width, new PartValue<PartSize>.Fixed(value));

    /// <summary>
    /// Sets the <c>width</c> property.
    /// </summary>
    public StyleBuilder Width(PartValue<PartSize> value) => Set(DesignVocabulary.Common.Width, value);

    /// <summary>
    /// Sets the <c>width</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Width(string authored) => Set(DesignVocabulary.Common.Width, PartValue<PartSize>.Of(authored));

    /// <summary>
    /// Sets the <c>height</c> property.
    /// </summary>
    public StyleBuilder Height(PartSize value) => Set(DesignVocabulary.Common.Height, new PartValue<PartSize>.Fixed(value));

    /// <summary>
    /// Sets the <c>height</c> property.
    /// </summary>
    public StyleBuilder Height(PartValue<PartSize> value) => Set(DesignVocabulary.Common.Height, value);

    /// <summary>
    /// Sets the <c>height</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Height(string authored) => Set(DesignVocabulary.Common.Height, PartValue<PartSize>.Of(authored));

    /// <summary>
    /// Sets the <c>minWidth</c> property.
    /// </summary>
    public StyleBuilder MinWidth(Length value) => Set(DesignVocabulary.Common.MinWidth, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>minWidth</c> property.
    /// </summary>
    public StyleBuilder MinWidth(PartValue<Length> value) => Set(DesignVocabulary.Common.MinWidth, value);

    /// <summary>
    /// Sets the <c>minWidth</c> property as a design writes it.
    /// </summary>
    public StyleBuilder MinWidth(string authored) => Set(DesignVocabulary.Common.MinWidth, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>minHeight</c> property.
    /// </summary>
    public StyleBuilder MinHeight(Length value) => Set(DesignVocabulary.Common.MinHeight, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>minHeight</c> property.
    /// </summary>
    public StyleBuilder MinHeight(PartValue<Length> value) => Set(DesignVocabulary.Common.MinHeight, value);

    /// <summary>
    /// Sets the <c>minHeight</c> property as a design writes it.
    /// </summary>
    public StyleBuilder MinHeight(string authored) => Set(DesignVocabulary.Common.MinHeight, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>maxWidth</c> property.
    /// </summary>
    public StyleBuilder MaxWidth(Length value) => Set(DesignVocabulary.Common.MaxWidth, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>maxWidth</c> property.
    /// </summary>
    public StyleBuilder MaxWidth(PartValue<Length> value) => Set(DesignVocabulary.Common.MaxWidth, value);

    /// <summary>
    /// Sets the <c>maxWidth</c> property as a design writes it.
    /// </summary>
    public StyleBuilder MaxWidth(string authored) => Set(DesignVocabulary.Common.MaxWidth, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>maxHeight</c> property.
    /// </summary>
    public StyleBuilder MaxHeight(Length value) => Set(DesignVocabulary.Common.MaxHeight, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>maxHeight</c> property.
    /// </summary>
    public StyleBuilder MaxHeight(PartValue<Length> value) => Set(DesignVocabulary.Common.MaxHeight, value);

    /// <summary>
    /// Sets the <c>maxHeight</c> property as a design writes it.
    /// </summary>
    public StyleBuilder MaxHeight(string authored) => Set(DesignVocabulary.Common.MaxHeight, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>x</c> property.
    /// </summary>
    public StyleBuilder X(Length value) => Set(DesignVocabulary.Common.X, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>x</c> property.
    /// </summary>
    public StyleBuilder X(PartValue<Length> value) => Set(DesignVocabulary.Common.X, value);

    /// <summary>
    /// Sets the <c>x</c> property as a design writes it.
    /// </summary>
    public StyleBuilder X(string authored) => Set(DesignVocabulary.Common.X, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>y</c> property.
    /// </summary>
    public StyleBuilder Y(Length value) => Set(DesignVocabulary.Common.Y, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>y</c> property.
    /// </summary>
    public StyleBuilder Y(PartValue<Length> value) => Set(DesignVocabulary.Common.Y, value);

    /// <summary>
    /// Sets the <c>y</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Y(string authored) => Set(DesignVocabulary.Common.Y, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>right</c> property.
    /// </summary>
    public StyleBuilder Right(Length value) => Set(DesignVocabulary.Common.Right, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>right</c> property.
    /// </summary>
    public StyleBuilder Right(PartValue<Length> value) => Set(DesignVocabulary.Common.Right, value);

    /// <summary>
    /// Sets the <c>right</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Right(string authored) => Set(DesignVocabulary.Common.Right, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>bottom</c> property.
    /// </summary>
    public StyleBuilder Bottom(Length value) => Set(DesignVocabulary.Common.Bottom, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>bottom</c> property.
    /// </summary>
    public StyleBuilder Bottom(PartValue<Length> value) => Set(DesignVocabulary.Common.Bottom, value);

    /// <summary>
    /// Sets the <c>bottom</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Bottom(string authored) => Set(DesignVocabulary.Common.Bottom, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>margin</c> property.
    /// </summary>
    public StyleBuilder Margin(Edges value) => Set(DesignVocabulary.Common.Margin, new PartValue<Edges>.Fixed(value));

    /// <summary>
    /// Sets the <c>margin</c> property.
    /// </summary>
    public StyleBuilder Margin(PartValue<Edges> value) => Set(DesignVocabulary.Common.Margin, value);

    /// <summary>
    /// Sets the <c>margin</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Margin(string authored) => Set(DesignVocabulary.Common.Margin, PartValue<Edges>.Of(authored));

    /// <summary>
    /// Sets the <c>align</c> property.
    /// </summary>
    public StyleBuilder Align(PartAlign value) => Set(DesignVocabulary.Common.Align, new PartValue<PartAlign>.Fixed(value));

    /// <summary>
    /// Sets the <c>align</c> property.
    /// </summary>
    public StyleBuilder Align(PartValue<PartAlign> value) => Set(DesignVocabulary.Common.Align, value);

    /// <summary>
    /// Sets the <c>align</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Align(string authored) => Set(DesignVocabulary.Common.Align, PartValue<PartAlign>.Of(authored));

    /// <summary>
    /// Sets the <c>valign</c> property.
    /// </summary>
    public StyleBuilder Valign(PartAlign value) => Set(DesignVocabulary.Common.Valign, new PartValue<PartAlign>.Fixed(value));

    /// <summary>
    /// Sets the <c>valign</c> property.
    /// </summary>
    public StyleBuilder Valign(PartValue<PartAlign> value) => Set(DesignVocabulary.Common.Valign, value);

    /// <summary>
    /// Sets the <c>valign</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Valign(string authored) => Set(DesignVocabulary.Common.Valign, PartValue<PartAlign>.Of(authored));

    /// <summary>
    /// Sets the <c>row</c> property.
    /// </summary>
    public StyleBuilder Row(int value) => Set(DesignVocabulary.Common.Row, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>row</c> property.
    /// </summary>
    public StyleBuilder Row(PartValue<int> value) => Set(DesignVocabulary.Common.Row, value);

    /// <summary>
    /// Sets the <c>row</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Row(string authored) => Set(DesignVocabulary.Common.Row, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>column</c> property.
    /// </summary>
    public StyleBuilder Column(int value) => Set(DesignVocabulary.Common.Column, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>column</c> property.
    /// </summary>
    public StyleBuilder Column(PartValue<int> value) => Set(DesignVocabulary.Common.Column, value);

    /// <summary>
    /// Sets the <c>column</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Column(string authored) => Set(DesignVocabulary.Common.Column, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>rowSpan</c> property.
    /// </summary>
    public StyleBuilder RowSpan(int value) => Set(DesignVocabulary.Common.RowSpan, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>rowSpan</c> property.
    /// </summary>
    public StyleBuilder RowSpan(PartValue<int> value) => Set(DesignVocabulary.Common.RowSpan, value);

    /// <summary>
    /// Sets the <c>rowSpan</c> property as a design writes it.
    /// </summary>
    public StyleBuilder RowSpan(string authored) => Set(DesignVocabulary.Common.RowSpan, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>columnSpan</c> property.
    /// </summary>
    public StyleBuilder ColumnSpan(int value) => Set(DesignVocabulary.Common.ColumnSpan, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>columnSpan</c> property.
    /// </summary>
    public StyleBuilder ColumnSpan(PartValue<int> value) => Set(DesignVocabulary.Common.ColumnSpan, value);

    /// <summary>
    /// Sets the <c>columnSpan</c> property as a design writes it.
    /// </summary>
    public StyleBuilder ColumnSpan(string authored) => Set(DesignVocabulary.Common.ColumnSpan, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>dock</c> property.
    /// </summary>
    public StyleBuilder Dock(DockSide value) => Set(DesignVocabulary.Common.Dock, new PartValue<DockSide>.Fixed(value));

    /// <summary>
    /// Sets the <c>dock</c> property.
    /// </summary>
    public StyleBuilder Dock(PartValue<DockSide> value) => Set(DesignVocabulary.Common.Dock, value);

    /// <summary>
    /// Sets the <c>dock</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Dock(string authored) => Set(DesignVocabulary.Common.Dock, PartValue<DockSide>.Of(authored));

    /// <summary>
    /// Sets the <c>layer</c> property.
    /// </summary>
    public StyleBuilder Layer(int value) => Set(DesignVocabulary.Common.Layer, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>layer</c> property.
    /// </summary>
    public StyleBuilder Layer(PartValue<int> value) => Set(DesignVocabulary.Common.Layer, value);

    /// <summary>
    /// Sets the <c>layer</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Layer(string authored) => Set(DesignVocabulary.Common.Layer, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>visible</c> property.
    /// </summary>
    public StyleBuilder Visible(bool value) => Set(DesignVocabulary.Common.Visible, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>visible</c> property.
    /// </summary>
    public StyleBuilder Visible(PartValue<bool> value) => Set(DesignVocabulary.Common.Visible, value);

    /// <summary>
    /// Sets the <c>visible</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Visible(string authored) => Set(DesignVocabulary.Common.Visible, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>opacity</c> property.
    /// </summary>
    public StyleBuilder Opacity(double value) => Set(DesignVocabulary.Common.Opacity, new PartValue<double>.Fixed(value));

    /// <summary>
    /// Sets the <c>opacity</c> property.
    /// </summary>
    public StyleBuilder Opacity(PartValue<double> value) => Set(DesignVocabulary.Common.Opacity, value);

    /// <summary>
    /// Sets the <c>opacity</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Opacity(string authored) => Set(DesignVocabulary.Common.Opacity, PartValue<double>.Of(authored));

    /// <summary>
    /// Sets the <c>clip</c> property.
    /// </summary>
    public StyleBuilder Clip(bool value) => Set(DesignVocabulary.Common.Clip, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>clip</c> property.
    /// </summary>
    public StyleBuilder Clip(PartValue<bool> value) => Set(DesignVocabulary.Common.Clip, value);

    /// <summary>
    /// Sets the <c>clip</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Clip(string authored) => Set(DesignVocabulary.Common.Clip, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>corners</c> property.
    /// </summary>
    public StyleBuilder Corners(Corners value) => Set(DesignVocabulary.Common.Corners, new PartValue<Corners>.Fixed(value));

    /// <summary>
    /// Sets the <c>corners</c> property.
    /// </summary>
    public StyleBuilder Corners(PartValue<Corners> value) => Set(DesignVocabulary.Common.Corners, value);

    /// <summary>
    /// Sets the <c>corners</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Corners(string authored) => Set(DesignVocabulary.Common.Corners, PartValue<Corners>.Of(authored));

    /// <summary>
    /// Sets the <c>padding</c> property.
    /// </summary>
    public StyleBuilder Padding(Edges value) => Set(DesignVocabulary.Common.Padding, new PartValue<Edges>.Fixed(value));

    /// <summary>
    /// Sets the <c>padding</c> property.
    /// </summary>
    public StyleBuilder Padding(PartValue<Edges> value) => Set(DesignVocabulary.Common.Padding, value);

    /// <summary>
    /// Sets the <c>padding</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Padding(string authored) => Set(DesignVocabulary.Common.Padding, PartValue<Edges>.Of(authored));

    /// <summary>
    /// Sets the <c>cursor</c> property.
    /// </summary>
    public StyleBuilder Cursor(PartCursor value) => Set(DesignVocabulary.Common.Cursor, new PartValue<PartCursor>.Fixed(value));

    /// <summary>
    /// Sets the <c>cursor</c> property.
    /// </summary>
    public StyleBuilder Cursor(PartValue<PartCursor> value) => Set(DesignVocabulary.Common.Cursor, value);

    /// <summary>
    /// Sets the <c>cursor</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Cursor(string authored) => Set(DesignVocabulary.Common.Cursor, PartValue<PartCursor>.Of(authored));

    /// <summary>
    /// Sets the <c>tabIndex</c> property.
    /// </summary>
    public StyleBuilder TabIndex(int value) => Set(DesignVocabulary.Common.TabIndex, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>tabIndex</c> property.
    /// </summary>
    public StyleBuilder TabIndex(PartValue<int> value) => Set(DesignVocabulary.Common.TabIndex, value);

    /// <summary>
    /// Sets the <c>tabIndex</c> property as a design writes it.
    /// </summary>
    public StyleBuilder TabIndex(string authored) => Set(DesignVocabulary.Common.TabIndex, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>blink</c> property.
    /// </summary>
    public StyleBuilder Blink(bool value) => Set(DesignVocabulary.Common.Blink, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>blink</c> property.
    /// </summary>
    public StyleBuilder Blink(PartValue<bool> value) => Set(DesignVocabulary.Common.Blink, value);

    /// <summary>
    /// Sets the <c>blink</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Blink(string authored) => Set(DesignVocabulary.Common.Blink, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>yield</c> property.
    /// </summary>
    public StyleBuilder Yield(int value) => Set(DesignVocabulary.Common.Yield, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>yield</c> property.
    /// </summary>
    public StyleBuilder Yield(PartValue<int> value) => Set(DesignVocabulary.Common.Yield, value);

    /// <summary>
    /// Sets the <c>yield</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Yield(string authored) => Set(DesignVocabulary.Common.Yield, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>focusable</c> property.
    /// </summary>
    public StyleBuilder Focusable(bool value) => Set(DesignVocabulary.Common.Focusable, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>focusable</c> property.
    /// </summary>
    public StyleBuilder Focusable(PartValue<bool> value) => Set(DesignVocabulary.Common.Focusable, value);

    /// <summary>
    /// Sets the <c>focusable</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Focusable(string authored) => Set(DesignVocabulary.Common.Focusable, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>dragsWindow</c> property.
    /// </summary>
    public StyleBuilder DragsWindow(bool value) => Set(DesignVocabulary.Common.DragsWindow, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>dragsWindow</c> property.
    /// </summary>
    public StyleBuilder DragsWindow(PartValue<bool> value) => Set(DesignVocabulary.Common.DragsWindow, value);

    /// <summary>
    /// Sets the <c>dragsWindow</c> property as a design writes it.
    /// </summary>
    public StyleBuilder DragsWindow(string authored) => Set(DesignVocabulary.Common.DragsWindow, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>name</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Name(string authored) => Set(DesignVocabulary.Common.Name, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>name</c> property.
    /// </summary>
    public StyleBuilder Name(PartValue<string> value) => Set(DesignVocabulary.Common.Name, value);

    /// <summary>
    /// Sets the <c>content</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Content(string authored) => Set(DesignVocabulary.Text.Content, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>content</c> property.
    /// </summary>
    public StyleBuilder Content(PartValue<string> value) => Set(DesignVocabulary.Text.Content, value);

    /// <summary>
    /// Sets the <c>placeholder</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Placeholder(string authored) => Set(DesignVocabulary.Text.Placeholder, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>placeholder</c> property.
    /// </summary>
    public StyleBuilder Placeholder(PartValue<string> value) => Set(DesignVocabulary.Text.Placeholder, value);

    /// <summary>
    /// Sets the <c>color</c> property.
    /// </summary>
    public StyleBuilder Color(RgbaColor value) => Set(DesignVocabulary.Text.Color, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>color</c> property.
    /// </summary>
    public StyleBuilder Color(PartValue<RgbaColor> value) => Set(DesignVocabulary.Text.Color, value);

    /// <summary>
    /// Sets the <c>color</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Color(string authored) => Set(DesignVocabulary.Text.Color, PartValue<RgbaColor>.Of(authored));

    /// <summary>
    /// Sets the <c>font</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Font(string authored) => Set(DesignVocabulary.Text.Font, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>font</c> property.
    /// </summary>
    public StyleBuilder Font(PartValue<string> value) => Set(DesignVocabulary.Text.Font, value);

    /// <summary>
    /// Sets the <c>size</c> property.
    /// </summary>
    public StyleBuilder Size(double value) => Set(DesignVocabulary.Text.Size, new PartValue<double>.Fixed(value));

    /// <summary>
    /// Sets the <c>size</c> property.
    /// </summary>
    public StyleBuilder Size(PartValue<double> value) => Set(DesignVocabulary.Text.Size, value);

    /// <summary>
    /// Sets the <c>size</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Size(string authored) => Set(DesignVocabulary.Text.Size, PartValue<double>.Of(authored));

    /// <summary>
    /// Sets the <c>weight</c> property.
    /// </summary>
    public StyleBuilder Weight(TextWeight value) => Set(DesignVocabulary.Text.Weight, new PartValue<TextWeight>.Fixed(value));

    /// <summary>
    /// Sets the <c>weight</c> property.
    /// </summary>
    public StyleBuilder Weight(PartValue<TextWeight> value) => Set(DesignVocabulary.Text.Weight, value);

    /// <summary>
    /// Sets the <c>weight</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Weight(string authored) => Set(DesignVocabulary.Text.Weight, PartValue<TextWeight>.Of(authored));

    /// <summary>
    /// Sets the <c>case</c> property.
    /// </summary>
    public StyleBuilder Case(TextCase value) => Set(DesignVocabulary.Text.Case, new PartValue<TextCase>.Fixed(value));

    /// <summary>
    /// Sets the <c>case</c> property.
    /// </summary>
    public StyleBuilder Case(PartValue<TextCase> value) => Set(DesignVocabulary.Text.Case, value);

    /// <summary>
    /// Sets the <c>case</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Case(string authored) => Set(DesignVocabulary.Text.Case, PartValue<TextCase>.Of(authored));

    /// <summary>
    /// Sets the <c>spacing</c> property.
    /// </summary>
    public StyleBuilder Spacing(TextSpacing value) => Set(DesignVocabulary.Text.Spacing, new PartValue<TextSpacing>.Fixed(value));

    /// <summary>
    /// Sets the <c>spacing</c> property.
    /// </summary>
    public StyleBuilder Spacing(PartValue<TextSpacing> value) => Set(DesignVocabulary.Text.Spacing, value);

    /// <summary>
    /// Sets the <c>spacing</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Spacing(string authored) => Set(DesignVocabulary.Text.Spacing, PartValue<TextSpacing>.Of(authored));

    /// <summary>
    /// Sets the <c>lineHeight</c> property.
    /// </summary>
    public StyleBuilder LineHeight(TextLineHeight value) => Set(DesignVocabulary.Text.LineHeight, new PartValue<TextLineHeight>.Fixed(value));

    /// <summary>
    /// Sets the <c>lineHeight</c> property.
    /// </summary>
    public StyleBuilder LineHeight(PartValue<TextLineHeight> value) => Set(DesignVocabulary.Text.LineHeight, value);

    /// <summary>
    /// Sets the <c>lineHeight</c> property as a design writes it.
    /// </summary>
    public StyleBuilder LineHeight(string authored) => Set(DesignVocabulary.Text.LineHeight, PartValue<TextLineHeight>.Of(authored));

    /// <summary>
    /// Sets the <c>textAlign</c> property.
    /// </summary>
    public StyleBuilder TextAlign(TextAlign value) => Set(DesignVocabulary.Text.TextAlign, new PartValue<TextAlign>.Fixed(value));

    /// <summary>
    /// Sets the <c>textAlign</c> property.
    /// </summary>
    public StyleBuilder TextAlign(PartValue<TextAlign> value) => Set(DesignVocabulary.Text.TextAlign, value);

    /// <summary>
    /// Sets the <c>textAlign</c> property as a design writes it.
    /// </summary>
    public StyleBuilder TextAlign(string authored) => Set(DesignVocabulary.Text.TextAlign, PartValue<TextAlign>.Of(authored));

    /// <summary>
    /// Sets the <c>baseline</c> property.
    /// </summary>
    public StyleBuilder Baseline(TextBaseline value) => Set(DesignVocabulary.Text.Baseline, new PartValue<TextBaseline>.Fixed(value));

    /// <summary>
    /// Sets the <c>baseline</c> property.
    /// </summary>
    public StyleBuilder Baseline(PartValue<TextBaseline> value) => Set(DesignVocabulary.Text.Baseline, value);

    /// <summary>
    /// Sets the <c>baseline</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Baseline(string authored) => Set(DesignVocabulary.Text.Baseline, PartValue<TextBaseline>.Of(authored));

    /// <summary>
    /// Sets the <c>alignBy</c> property.
    /// </summary>
    public StyleBuilder AlignBy(TextAlignBy value) => Set(DesignVocabulary.Text.AlignBy, new PartValue<TextAlignBy>.Fixed(value));

    /// <summary>
    /// Sets the <c>alignBy</c> property.
    /// </summary>
    public StyleBuilder AlignBy(PartValue<TextAlignBy> value) => Set(DesignVocabulary.Text.AlignBy, value);

    /// <summary>
    /// Sets the <c>alignBy</c> property as a design writes it.
    /// </summary>
    public StyleBuilder AlignBy(string authored) => Set(DesignVocabulary.Text.AlignBy, PartValue<TextAlignBy>.Of(authored));

    /// <summary>
    /// Sets the <c>snap</c> property.
    /// </summary>
    public StyleBuilder Snap(TextSnap value) => Set(DesignVocabulary.Text.Snap, new PartValue<TextSnap>.Fixed(value));

    /// <summary>
    /// Sets the <c>snap</c> property.
    /// </summary>
    public StyleBuilder Snap(PartValue<TextSnap> value) => Set(DesignVocabulary.Text.Snap, value);

    /// <summary>
    /// Sets the <c>snap</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Snap(string authored) => Set(DesignVocabulary.Text.Snap, PartValue<TextSnap>.Of(authored));

    /// <summary>
    /// Sets the <c>wrap</c> property.
    /// </summary>
    public StyleBuilder Wrap(TextWrap value) => Set(DesignVocabulary.Text.Wrap, new PartValue<TextWrap>.Fixed(value));

    /// <summary>
    /// Sets the <c>wrap</c> property.
    /// </summary>
    public StyleBuilder Wrap(PartValue<TextWrap> value) => Set(DesignVocabulary.Text.Wrap, value);

    /// <summary>
    /// Sets the <c>wrap</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Wrap(string authored) => Set(DesignVocabulary.Text.Wrap, PartValue<TextWrap>.Of(authored));

    /// <summary>
    /// Sets the <c>trim</c> property.
    /// </summary>
    public StyleBuilder Trim(TextTrim value) => Set(DesignVocabulary.Text.Trim, new PartValue<TextTrim>.Fixed(value));

    /// <summary>
    /// Sets the <c>trim</c> property.
    /// </summary>
    public StyleBuilder Trim(PartValue<TextTrim> value) => Set(DesignVocabulary.Text.Trim, value);

    /// <summary>
    /// Sets the <c>trim</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Trim(string authored) => Set(DesignVocabulary.Text.Trim, PartValue<TextTrim>.Of(authored));

    /// <summary>
    /// Sets the <c>maxLines</c> property.
    /// </summary>
    public StyleBuilder MaxLines(int value) => Set(DesignVocabulary.Text.MaxLines, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>maxLines</c> property.
    /// </summary>
    public StyleBuilder MaxLines(PartValue<int> value) => Set(DesignVocabulary.Text.MaxLines, value);

    /// <summary>
    /// Sets the <c>maxLines</c> property as a design writes it.
    /// </summary>
    public StyleBuilder MaxLines(string authored) => Set(DesignVocabulary.Text.MaxLines, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>smoothing</c> property.
    /// </summary>
    public StyleBuilder Smoothing(TextSmoothing value) => Set(DesignVocabulary.Text.Smoothing, new PartValue<TextSmoothing>.Fixed(value));

    /// <summary>
    /// Sets the <c>smoothing</c> property.
    /// </summary>
    public StyleBuilder Smoothing(PartValue<TextSmoothing> value) => Set(DesignVocabulary.Text.Smoothing, value);

    /// <summary>
    /// Sets the <c>smoothing</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Smoothing(string authored) => Set(DesignVocabulary.Text.Smoothing, PartValue<TextSmoothing>.Of(authored));

    /// <summary>
    /// Sets the <c>selectable</c> property.
    /// </summary>
    public StyleBuilder Selectable(bool value) => Set(DesignVocabulary.Text.Selectable, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>selectable</c> property.
    /// </summary>
    public StyleBuilder Selectable(PartValue<bool> value) => Set(DesignVocabulary.Text.Selectable, value);

    /// <summary>
    /// Sets the <c>selectable</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Selectable(string authored) => Set(DesignVocabulary.Text.Selectable, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>links</c> property: web addresses in the text open in the browser on a click.
    /// </summary>
    public StyleBuilder Links(bool value) => Set(DesignVocabulary.Text.Links, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>links</c> property.
    /// </summary>
    public StyleBuilder Links(PartValue<bool> value) => Set(DesignVocabulary.Text.Links, value);

    /// <summary>
    /// Sets the <c>links</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Links(string authored) => Set(DesignVocabulary.Text.Links, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>linkColor</c> property.
    /// </summary>
    public StyleBuilder LinkColor(RgbaColor value) => Set(DesignVocabulary.Text.LinkColor, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>linkColor</c> property.
    /// </summary>
    public StyleBuilder LinkColor(PartValue<RgbaColor> value) => Set(DesignVocabulary.Text.LinkColor, value);

    /// <summary>
    /// Sets the <c>linkColor</c> property as a design writes it: a colour, or a token or theme colour by name.
    /// </summary>
    public StyleBuilder LinkColor(string authored) => Set(DesignVocabulary.Text.LinkColor, PartValue<RgbaColor>.Of(authored));

    /// <summary>
    /// Sets the <c>source</c> property.
    /// </summary>
    public StyleBuilder Source(ImageSource value) => Set(DesignVocabulary.Image.Source, new PartValue<ImageSource>.Fixed(value));

    /// <summary>
    /// Sets the <c>source</c> property.
    /// </summary>
    public StyleBuilder Source(PartValue<ImageSource> value) => Set(DesignVocabulary.Image.Source, value);

    /// <summary>
    /// Sets the <c>source</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Source(string authored) => Set(DesignVocabulary.Image.Source, PartValue<ImageSource>.Of(authored));

    /// <summary>
    /// Sets the <c>fit</c> property.
    /// </summary>
    public StyleBuilder Fit(ImageFit value) => Set(DesignVocabulary.Image.Fit, new PartValue<ImageFit>.Fixed(value));

    /// <summary>
    /// Sets the <c>fit</c> property.
    /// </summary>
    public StyleBuilder Fit(PartValue<ImageFit> value) => Set(DesignVocabulary.Image.Fit, value);

    /// <summary>
    /// Sets the <c>fit</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Fit(string authored) => Set(DesignVocabulary.Image.Fit, PartValue<ImageFit>.Of(authored));

    /// <summary>
    /// Sets the <c>sampling</c> property.
    /// </summary>
    public StyleBuilder Sampling(ImageSampling value) => Set(DesignVocabulary.Image.Sampling, new PartValue<ImageSampling>.Fixed(value));

    /// <summary>
    /// Sets the <c>sampling</c> property.
    /// </summary>
    public StyleBuilder Sampling(PartValue<ImageSampling> value) => Set(DesignVocabulary.Image.Sampling, value);

    /// <summary>
    /// Sets the <c>sampling</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Sampling(string authored) => Set(DesignVocabulary.Image.Sampling, PartValue<ImageSampling>.Of(authored));

    /// <summary>
    /// Sets the <c>edges</c> property.
    /// </summary>
    public StyleBuilder Edges(EdgeSmoothing value) => Set(DesignVocabulary.Image.Edges, new PartValue<EdgeSmoothing>.Fixed(value));

    /// <summary>
    /// Sets the <c>edges</c> property.
    /// </summary>
    public StyleBuilder Edges(PartValue<EdgeSmoothing> value) => Set(DesignVocabulary.Image.Edges, value);

    /// <summary>
    /// Sets the <c>edges</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Edges(string authored) => Set(DesignVocabulary.Image.Edges, PartValue<EdgeSmoothing>.Of(authored));

    /// <summary>
    /// Sets the <c>figure</c> property.
    /// </summary>
    public StyleBuilder Figure(ShapeFigure value) => Set(DesignVocabulary.Shape.Figure, new PartValue<ShapeFigure>.Fixed(value));

    /// <summary>
    /// Sets the <c>figure</c> property.
    /// </summary>
    public StyleBuilder Figure(PartValue<ShapeFigure> value) => Set(DesignVocabulary.Shape.Figure, value);

    /// <summary>
    /// Sets the <c>figure</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Figure(string authored) => Set(DesignVocabulary.Shape.Figure, PartValue<ShapeFigure>.Of(authored));

    /// <summary>
    /// Sets the <c>stroke</c> property.
    /// </summary>
    public StyleBuilder Stroke(RgbaColor value) => Set(DesignVocabulary.Shape.Stroke, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>stroke</c> property.
    /// </summary>
    public StyleBuilder Stroke(PartValue<RgbaColor> value) => Set(DesignVocabulary.Shape.Stroke, value);

    /// <summary>
    /// Sets the <c>stroke</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Stroke(string authored) => Set(DesignVocabulary.Shape.Stroke, PartValue<RgbaColor>.Of(authored));

    /// <summary>
    /// Sets the <c>strokeWidth</c> property.
    /// </summary>
    public StyleBuilder StrokeWidth(Length value) => Set(DesignVocabulary.Shape.StrokeWidth, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>strokeWidth</c> property.
    /// </summary>
    public StyleBuilder StrokeWidth(PartValue<Length> value) => Set(DesignVocabulary.Shape.StrokeWidth, value);

    /// <summary>
    /// Sets the <c>strokeWidth</c> property as a design writes it.
    /// </summary>
    public StyleBuilder StrokeWidth(string authored) => Set(DesignVocabulary.Shape.StrokeWidth, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>cap</c> property.
    /// </summary>
    public StyleBuilder Cap(StrokeCap value) => Set(DesignVocabulary.Shape.Cap, new PartValue<StrokeCap>.Fixed(value));

    /// <summary>
    /// Sets the <c>cap</c> property.
    /// </summary>
    public StyleBuilder Cap(PartValue<StrokeCap> value) => Set(DesignVocabulary.Shape.Cap, value);

    /// <summary>
    /// Sets the <c>cap</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Cap(string authored) => Set(DesignVocabulary.Shape.Cap, PartValue<StrokeCap>.Of(authored));

    /// <summary>
    /// Sets the <c>join</c> property.
    /// </summary>
    public StyleBuilder Join(StrokeJoin value) => Set(DesignVocabulary.Shape.Join, new PartValue<StrokeJoin>.Fixed(value));

    /// <summary>
    /// Sets the <c>join</c> property.
    /// </summary>
    public StyleBuilder Join(PartValue<StrokeJoin> value) => Set(DesignVocabulary.Shape.Join, value);

    /// <summary>
    /// Sets the <c>join</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Join(string authored) => Set(DesignVocabulary.Shape.Join, PartValue<StrokeJoin>.Of(authored));

    /// <summary>
    /// Sets the <c>direction</c> property.
    /// </summary>
    public StyleBuilder Direction(RepeatDirection value) => Set(DesignVocabulary.Repeat.Direction, new PartValue<RepeatDirection>.Fixed(value));

    /// <summary>
    /// Sets the <c>direction</c> property.
    /// </summary>
    public StyleBuilder Direction(PartValue<RepeatDirection> value) => Set(DesignVocabulary.Repeat.Direction, value);

    /// <summary>
    /// Sets the <c>direction</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Direction(string authored) => Set(DesignVocabulary.Repeat.Direction, PartValue<RepeatDirection>.Of(authored));

    /// <summary>
    /// Sets the <c>groupBy</c> property as a design writes it.
    /// </summary>
    public StyleBuilder GroupBy(string authored) => Set(DesignVocabulary.Repeat.GroupBy, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>groupBy</c> property.
    /// </summary>
    public StyleBuilder GroupBy(PartValue<string> value) => Set(DesignVocabulary.Repeat.GroupBy, value);

    /// <summary>
    /// Sets the <c>axis</c> property.
    /// </summary>
    public StyleBuilder Axis(ScrollAxis value) => Set(DesignVocabulary.Scroll.Axis, new PartValue<ScrollAxis>.Fixed(value));

    /// <summary>
    /// Sets the <c>axis</c> property.
    /// </summary>
    public StyleBuilder Axis(PartValue<ScrollAxis> value) => Set(DesignVocabulary.Scroll.Axis, value);

    /// <summary>
    /// Sets the <c>axis</c> property as a design writes it.
    /// </summary>
    public StyleBuilder Axis(string authored) => Set(DesignVocabulary.Scroll.Axis, PartValue<ScrollAxis>.Of(authored));

    /// <summary>
    /// Sets the <c>wheelStep</c> property.
    /// </summary>
    public StyleBuilder WheelStep(Length value) => Set(DesignVocabulary.Scroll.WheelStep, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>wheelStep</c> property.
    /// </summary>
    public StyleBuilder WheelStep(PartValue<Length> value) => Set(DesignVocabulary.Scroll.WheelStep, value);

    /// <summary>
    /// Sets the <c>wheelStep</c> property as a design writes it.
    /// </summary>
    public StyleBuilder WheelStep(string authored) => Set(DesignVocabulary.Scroll.WheelStep, PartValue<Length>.Of(authored));
}
