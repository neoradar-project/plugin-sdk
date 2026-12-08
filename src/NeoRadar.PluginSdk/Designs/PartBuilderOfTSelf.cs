using System;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents the properties every block takes, each method setting one row of the vocabulary.
/// </summary>
/// <remarks>A string is taken as a design writes it: a token's name, a key, a rule or text, read when it is drawn.</remarks>
public abstract class PartBuilder<TSelf> : PartBuilder
    where TSelf : PartBuilder<TSelf>
{
    private protected PartBuilder(string block, string? id)
        : base(block, id)
    {
    }

    private TSelf This => (TSelf)this;

    /// <summary>
    /// Sets any row of this block or of every block, where a row of another block is ignored with a finding.
    /// </summary>
    public TSelf Set<T>(ValueProperty<T> property, WrittenValue<T>? value)
        where T : notnull
    {
        if (value is not null) Recorded.Values.Add(new(MemberOf(property), value));
        return This;
    }

    // A row of another block carries that block, so the client refuses it as it does a call made in process.
    private string MemberOf<T>(ValueProperty<T> property)
        where T : notnull
        => property.Block is string block && block != Recorded.Block ? $"{block}.{property.Name}" : property.Name;

    /// <summary>
    /// Applies named styles, in the order given, before the part's own values.
    /// </summary>
    public TSelf Style(params string[] names)
    {
        Recorded.Styles.Add([.. names]);
        return This;
    }

    /// <summary>
    /// Declares an author-defined state, which holds while its condition does.
    /// </summary>
    public TSelf State(string name, Condition holdsWhile)
    {
        Recorded.States.Add(new(name, holdsWhile));
        return This;
    }

    /// <summary>
    /// Names the action an event runs.
    /// </summary>
    /// <param name="action">An action reference, as a design writes one.</param>
    public TSelf Event(DesignEvent on, string action)
    {
        Recorded.Events.Add(new(on, action));
        return This;
    }

    /// <summary>
    /// Sets values that hold while a built-in state does; one more <c>When</c> inside makes a pair.
    /// </summary>
    public TSelf When(DesignState state, Action<TSelf> values) => When(new RecordedTest(state, null, null), values);

    /// <summary>
    /// Sets values that hold while one of the part's own states does.
    /// </summary>
    public TSelf When(string authorState, Action<TSelf> values) => When(new RecordedTest(null, authorState, null), values);

    /// <summary>
    /// Sets values that hold while the nearest ancestor with this id is in a built-in state.
    /// </summary>
    public TSelf When(string ancestorId, DesignState state, Action<TSelf> values) => When(new RecordedTest(state, null, ancestorId), values);

    /// <summary>
    /// Sets values that hold while the nearest ancestor with this id is in one of its own states.
    /// </summary>
    public TSelf When(string ancestorId, string authorState, Action<TSelf> values)
        => When(new RecordedTest(null, authorState, ancestorId), values);

    /// <summary>
    /// Sets which part of its input this child draws, ignored with a finding on a child of any other block.
    /// </summary>
    public TSelf Part(InputPart part)
    {
        Recorded.Fixed.Add(new("part", part));
        return This;
    }

    /// <summary>
    /// Sets the condition under which the part is drawn and takes room.
    /// </summary>
    public TSelf AppliesWhile(Condition holds) => Record("applyWhen", new RecordedApplies(holds));

    /// <summary>
    /// Sets the layers of paint, the first at the back.
    /// </summary>
    public TSelf Fill(params WrittenPaint[] layers) => Record("fill", new RecordedList([.. layers]));

    /// <summary>
    /// Sets one layer of paint, a colour as a design writes it.
    /// </summary>
    public TSelf Fill(string colour) => Fill(new WrittenPaint.Colour(PartValue<RgbaColor>.Of(colour)));

    /// <summary>
    /// Sets the borders, drawn from the outside in.
    /// </summary>
    public TSelf Border(params WrittenBorder[] layers) => Record("border", new RecordedList([.. layers]));

    /// <summary>
    /// Sets the bevelled edge.
    /// </summary>
    public TSelf Edge(WrittenBevel bevel) => Record("edge", bevel);

    /// <summary>
    /// Sets the shadows.
    /// </summary>
    public TSelf Shadow(params WrittenShadow[] layers) => Record("shadow", new RecordedList([.. layers]));

    /// <summary>
    /// Sets the tooltip's text as a design writes it.
    /// </summary>
    public TSelf Tooltip(string authored) => Record("tooltip", new RecordedTooltipText(PartValue<string>.Of(authored)));

    /// <summary>
    /// Sets a tooltip pane, which must be a <c>tooltip</c> pane by name.
    /// </summary>
    public TSelf Tooltip(PaneReference pane) => Record("tooltip", new RecordedTooltipPane(pane));

    /// <summary>
    /// Places the part against an edge of an earlier sibling.
    /// </summary>
    /// <param name="to">The id of an earlier sibling; the nearest one with it.</param>
    public TSelf Anchor(string to, PartValue<AnchorEdge> edge, PartValue<Length>? offset = null)
        => Record("anchor", new RecordedAnchor(to, edge, offset ?? default(Length)));

    /// <summary>
    /// Sets the area of the part that takes input.
    /// </summary>
    public TSelf Hit(PartHit hit) => Set(DesignVocabulary.Common.Hit, (PartValue<PartHit>)hit);

    /// <summary>
    /// Sets the area of the part that takes input as its box moved in on each side.
    /// </summary>
    /// <param name="inset">How far inside the part's box input is taken, where negative reaches outside it.</param>
    public TSelf Hit(PartValue<Edges> inset) => Record("hit", new RecordedHitInset(inset));

    private protected abstract TSelf NewStateBlock();

    private protected TSelf Record(string property, object value)
    {
        Recorded.Values.Add(new(property, value));
        return This;
    }

    private protected TSelf Hold(string role, PartBuilder part)
    {
        Recorded.Roles.Add(new(role, part.Recorded));
        return This;
    }

    private TSelf When(RecordedTest test, Action<TSelf> values)
    {
        TSelf block = NewStateBlock();
        values(block);
        Recorded.Blocks.Add(new(test, block.Recorded));
        return This;
    }

    /// <summary>
    /// Sets the <c>width</c> property.
    /// </summary>
    public TSelf Width(PartSize value) => Set(DesignVocabulary.Common.Width, new PartValue<PartSize>.Fixed(value));

    /// <summary>
    /// Sets the <c>width</c> property.
    /// </summary>
    public TSelf Width(PartValue<PartSize> value) => Set(DesignVocabulary.Common.Width, value);

    /// <summary>
    /// Sets the <c>width</c> property as a design writes it.
    /// </summary>
    public TSelf Width(string authored) => Set(DesignVocabulary.Common.Width, PartValue<PartSize>.Of(authored));

    /// <summary>
    /// Sets the <c>height</c> property.
    /// </summary>
    public TSelf Height(PartSize value) => Set(DesignVocabulary.Common.Height, new PartValue<PartSize>.Fixed(value));

    /// <summary>
    /// Sets the <c>height</c> property.
    /// </summary>
    public TSelf Height(PartValue<PartSize> value) => Set(DesignVocabulary.Common.Height, value);

    /// <summary>
    /// Sets the <c>height</c> property as a design writes it.
    /// </summary>
    public TSelf Height(string authored) => Set(DesignVocabulary.Common.Height, PartValue<PartSize>.Of(authored));

    /// <summary>
    /// Sets the <c>minWidth</c> property.
    /// </summary>
    public TSelf MinWidth(Length value) => Set(DesignVocabulary.Common.MinWidth, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>minWidth</c> property.
    /// </summary>
    public TSelf MinWidth(PartValue<Length> value) => Set(DesignVocabulary.Common.MinWidth, value);

    /// <summary>
    /// Sets the <c>minWidth</c> property as a design writes it.
    /// </summary>
    public TSelf MinWidth(string authored) => Set(DesignVocabulary.Common.MinWidth, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>minHeight</c> property.
    /// </summary>
    public TSelf MinHeight(Length value) => Set(DesignVocabulary.Common.MinHeight, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>minHeight</c> property.
    /// </summary>
    public TSelf MinHeight(PartValue<Length> value) => Set(DesignVocabulary.Common.MinHeight, value);

    /// <summary>
    /// Sets the <c>minHeight</c> property as a design writes it.
    /// </summary>
    public TSelf MinHeight(string authored) => Set(DesignVocabulary.Common.MinHeight, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>maxWidth</c> property.
    /// </summary>
    public TSelf MaxWidth(Length value) => Set(DesignVocabulary.Common.MaxWidth, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>maxWidth</c> property.
    /// </summary>
    public TSelf MaxWidth(PartValue<Length> value) => Set(DesignVocabulary.Common.MaxWidth, value);

    /// <summary>
    /// Sets the <c>maxWidth</c> property as a design writes it.
    /// </summary>
    public TSelf MaxWidth(string authored) => Set(DesignVocabulary.Common.MaxWidth, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>maxHeight</c> property.
    /// </summary>
    public TSelf MaxHeight(Length value) => Set(DesignVocabulary.Common.MaxHeight, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>maxHeight</c> property.
    /// </summary>
    public TSelf MaxHeight(PartValue<Length> value) => Set(DesignVocabulary.Common.MaxHeight, value);

    /// <summary>
    /// Sets the <c>maxHeight</c> property as a design writes it.
    /// </summary>
    public TSelf MaxHeight(string authored) => Set(DesignVocabulary.Common.MaxHeight, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>x</c> property.
    /// </summary>
    public TSelf X(Length value) => Set(DesignVocabulary.Common.X, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>x</c> property.
    /// </summary>
    public TSelf X(PartValue<Length> value) => Set(DesignVocabulary.Common.X, value);

    /// <summary>
    /// Sets the <c>x</c> property as a design writes it.
    /// </summary>
    public TSelf X(string authored) => Set(DesignVocabulary.Common.X, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>y</c> property.
    /// </summary>
    public TSelf Y(Length value) => Set(DesignVocabulary.Common.Y, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>y</c> property.
    /// </summary>
    public TSelf Y(PartValue<Length> value) => Set(DesignVocabulary.Common.Y, value);

    /// <summary>
    /// Sets the <c>y</c> property as a design writes it.
    /// </summary>
    public TSelf Y(string authored) => Set(DesignVocabulary.Common.Y, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>right</c> property.
    /// </summary>
    public TSelf Right(Length value) => Set(DesignVocabulary.Common.Right, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>right</c> property.
    /// </summary>
    public TSelf Right(PartValue<Length> value) => Set(DesignVocabulary.Common.Right, value);

    /// <summary>
    /// Sets the <c>right</c> property as a design writes it.
    /// </summary>
    public TSelf Right(string authored) => Set(DesignVocabulary.Common.Right, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>bottom</c> property.
    /// </summary>
    public TSelf Bottom(Length value) => Set(DesignVocabulary.Common.Bottom, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>bottom</c> property.
    /// </summary>
    public TSelf Bottom(PartValue<Length> value) => Set(DesignVocabulary.Common.Bottom, value);

    /// <summary>
    /// Sets the <c>bottom</c> property as a design writes it.
    /// </summary>
    public TSelf Bottom(string authored) => Set(DesignVocabulary.Common.Bottom, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>margin</c> property.
    /// </summary>
    public TSelf Margin(Edges value) => Set(DesignVocabulary.Common.Margin, new PartValue<Edges>.Fixed(value));

    /// <summary>
    /// Sets the <c>margin</c> property.
    /// </summary>
    public TSelf Margin(PartValue<Edges> value) => Set(DesignVocabulary.Common.Margin, value);

    /// <summary>
    /// Sets the <c>margin</c> property as a design writes it.
    /// </summary>
    public TSelf Margin(string authored) => Set(DesignVocabulary.Common.Margin, PartValue<Edges>.Of(authored));

    /// <summary>
    /// Sets the <c>align</c> property.
    /// </summary>
    public TSelf Align(PartAlign value) => Set(DesignVocabulary.Common.Align, new PartValue<PartAlign>.Fixed(value));

    /// <summary>
    /// Sets the <c>align</c> property.
    /// </summary>
    public TSelf Align(PartValue<PartAlign> value) => Set(DesignVocabulary.Common.Align, value);

    /// <summary>
    /// Sets the <c>align</c> property as a design writes it.
    /// </summary>
    public TSelf Align(string authored) => Set(DesignVocabulary.Common.Align, PartValue<PartAlign>.Of(authored));

    /// <summary>
    /// Sets the <c>valign</c> property.
    /// </summary>
    public TSelf Valign(PartAlign value) => Set(DesignVocabulary.Common.Valign, new PartValue<PartAlign>.Fixed(value));

    /// <summary>
    /// Sets the <c>valign</c> property.
    /// </summary>
    public TSelf Valign(PartValue<PartAlign> value) => Set(DesignVocabulary.Common.Valign, value);

    /// <summary>
    /// Sets the <c>valign</c> property as a design writes it.
    /// </summary>
    public TSelf Valign(string authored) => Set(DesignVocabulary.Common.Valign, PartValue<PartAlign>.Of(authored));

    /// <summary>
    /// Sets the <c>row</c> property.
    /// </summary>
    public TSelf Row(int value) => Set(DesignVocabulary.Common.Row, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>row</c> property.
    /// </summary>
    public TSelf Row(PartValue<int> value) => Set(DesignVocabulary.Common.Row, value);

    /// <summary>
    /// Sets the <c>row</c> property as a design writes it.
    /// </summary>
    public TSelf Row(string authored) => Set(DesignVocabulary.Common.Row, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>column</c> property.
    /// </summary>
    public TSelf Column(int value) => Set(DesignVocabulary.Common.Column, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>column</c> property.
    /// </summary>
    public TSelf Column(PartValue<int> value) => Set(DesignVocabulary.Common.Column, value);

    /// <summary>
    /// Sets the <c>column</c> property as a design writes it.
    /// </summary>
    public TSelf Column(string authored) => Set(DesignVocabulary.Common.Column, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>rowSpan</c> property.
    /// </summary>
    public TSelf RowSpan(int value) => Set(DesignVocabulary.Common.RowSpan, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>rowSpan</c> property.
    /// </summary>
    public TSelf RowSpan(PartValue<int> value) => Set(DesignVocabulary.Common.RowSpan, value);

    /// <summary>
    /// Sets the <c>rowSpan</c> property as a design writes it.
    /// </summary>
    public TSelf RowSpan(string authored) => Set(DesignVocabulary.Common.RowSpan, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>columnSpan</c> property.
    /// </summary>
    public TSelf ColumnSpan(int value) => Set(DesignVocabulary.Common.ColumnSpan, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>columnSpan</c> property.
    /// </summary>
    public TSelf ColumnSpan(PartValue<int> value) => Set(DesignVocabulary.Common.ColumnSpan, value);

    /// <summary>
    /// Sets the <c>columnSpan</c> property as a design writes it.
    /// </summary>
    public TSelf ColumnSpan(string authored) => Set(DesignVocabulary.Common.ColumnSpan, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>dock</c> property.
    /// </summary>
    public TSelf Dock(DockSide value) => Set(DesignVocabulary.Common.Dock, new PartValue<DockSide>.Fixed(value));

    /// <summary>
    /// Sets the <c>dock</c> property.
    /// </summary>
    public TSelf Dock(PartValue<DockSide> value) => Set(DesignVocabulary.Common.Dock, value);

    /// <summary>
    /// Sets the <c>dock</c> property as a design writes it.
    /// </summary>
    public TSelf Dock(string authored) => Set(DesignVocabulary.Common.Dock, PartValue<DockSide>.Of(authored));

    /// <summary>
    /// Sets the <c>layer</c> property.
    /// </summary>
    public TSelf Layer(int value) => Set(DesignVocabulary.Common.Layer, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>layer</c> property.
    /// </summary>
    public TSelf Layer(PartValue<int> value) => Set(DesignVocabulary.Common.Layer, value);

    /// <summary>
    /// Sets the <c>layer</c> property as a design writes it.
    /// </summary>
    public TSelf Layer(string authored) => Set(DesignVocabulary.Common.Layer, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>visible</c> property.
    /// </summary>
    public TSelf Visible(bool value) => Set(DesignVocabulary.Common.Visible, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>visible</c> property.
    /// </summary>
    public TSelf Visible(PartValue<bool> value) => Set(DesignVocabulary.Common.Visible, value);

    /// <summary>
    /// Sets the <c>visible</c> property as a design writes it.
    /// </summary>
    public TSelf Visible(string authored) => Set(DesignVocabulary.Common.Visible, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>opacity</c> property.
    /// </summary>
    public TSelf Opacity(double value) => Set(DesignVocabulary.Common.Opacity, new PartValue<double>.Fixed(value));

    /// <summary>
    /// Sets the <c>opacity</c> property.
    /// </summary>
    public TSelf Opacity(PartValue<double> value) => Set(DesignVocabulary.Common.Opacity, value);

    /// <summary>
    /// Sets the <c>opacity</c> property as a design writes it.
    /// </summary>
    public TSelf Opacity(string authored) => Set(DesignVocabulary.Common.Opacity, PartValue<double>.Of(authored));

    /// <summary>
    /// Sets the <c>clip</c> property.
    /// </summary>
    public TSelf Clip(bool value) => Set(DesignVocabulary.Common.Clip, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>clip</c> property.
    /// </summary>
    public TSelf Clip(PartValue<bool> value) => Set(DesignVocabulary.Common.Clip, value);

    /// <summary>
    /// Sets the <c>clip</c> property as a design writes it.
    /// </summary>
    public TSelf Clip(string authored) => Set(DesignVocabulary.Common.Clip, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>corners</c> property.
    /// </summary>
    public TSelf Corners(Corners value) => Set(DesignVocabulary.Common.Corners, new PartValue<Corners>.Fixed(value));

    /// <summary>
    /// Sets the <c>corners</c> property.
    /// </summary>
    public TSelf Corners(PartValue<Corners> value) => Set(DesignVocabulary.Common.Corners, value);

    /// <summary>
    /// Sets the <c>corners</c> property as a design writes it.
    /// </summary>
    public TSelf Corners(string authored) => Set(DesignVocabulary.Common.Corners, PartValue<Corners>.Of(authored));

    /// <summary>
    /// Sets the <c>padding</c> property.
    /// </summary>
    public TSelf Padding(Edges value) => Set(DesignVocabulary.Common.Padding, new PartValue<Edges>.Fixed(value));

    /// <summary>
    /// Sets the <c>padding</c> property.
    /// </summary>
    public TSelf Padding(PartValue<Edges> value) => Set(DesignVocabulary.Common.Padding, value);

    /// <summary>
    /// Sets the <c>padding</c> property as a design writes it.
    /// </summary>
    public TSelf Padding(string authored) => Set(DesignVocabulary.Common.Padding, PartValue<Edges>.Of(authored));

    /// <summary>
    /// Sets the <c>cursor</c> property.
    /// </summary>
    public TSelf Cursor(PartCursor value) => Set(DesignVocabulary.Common.Cursor, new PartValue<PartCursor>.Fixed(value));

    /// <summary>
    /// Sets the <c>cursor</c> property.
    /// </summary>
    public TSelf Cursor(PartValue<PartCursor> value) => Set(DesignVocabulary.Common.Cursor, value);

    /// <summary>
    /// Sets the <c>cursor</c> property as a design writes it.
    /// </summary>
    public TSelf Cursor(string authored) => Set(DesignVocabulary.Common.Cursor, PartValue<PartCursor>.Of(authored));

    /// <summary>
    /// Sets the <c>tabIndex</c> property.
    /// </summary>
    public TSelf TabIndex(int value) => Set(DesignVocabulary.Common.TabIndex, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>tabIndex</c> property.
    /// </summary>
    public TSelf TabIndex(PartValue<int> value) => Set(DesignVocabulary.Common.TabIndex, value);

    /// <summary>
    /// Sets the <c>tabIndex</c> property as a design writes it.
    /// </summary>
    public TSelf TabIndex(string authored) => Set(DesignVocabulary.Common.TabIndex, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>blink</c> property.
    /// </summary>
    public TSelf Blink(bool value) => Set(DesignVocabulary.Common.Blink, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>blink</c> property.
    /// </summary>
    public TSelf Blink(PartValue<bool> value) => Set(DesignVocabulary.Common.Blink, value);

    /// <summary>
    /// Sets the <c>blink</c> property as a design writes it.
    /// </summary>
    public TSelf Blink(string authored) => Set(DesignVocabulary.Common.Blink, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>yield</c> property.
    /// </summary>
    public TSelf Yield(int value) => Set(DesignVocabulary.Common.Yield, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>yield</c> property.
    /// </summary>
    public TSelf Yield(PartValue<int> value) => Set(DesignVocabulary.Common.Yield, value);

    /// <summary>
    /// Sets the <c>yield</c> property as a design writes it.
    /// </summary>
    public TSelf Yield(string authored) => Set(DesignVocabulary.Common.Yield, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>focusable</c> property.
    /// </summary>
    public TSelf Focusable(bool value) => Set(DesignVocabulary.Common.Focusable, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>focusable</c> property.
    /// </summary>
    public TSelf Focusable(PartValue<bool> value) => Set(DesignVocabulary.Common.Focusable, value);

    /// <summary>
    /// Sets the <c>focusable</c> property as a design writes it.
    /// </summary>
    public TSelf Focusable(string authored) => Set(DesignVocabulary.Common.Focusable, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>dragsWindow</c> property.
    /// </summary>
    public TSelf DragsWindow(bool value) => Set(DesignVocabulary.Common.DragsWindow, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>dragsWindow</c> property.
    /// </summary>
    public TSelf DragsWindow(PartValue<bool> value) => Set(DesignVocabulary.Common.DragsWindow, value);

    /// <summary>
    /// Sets the <c>dragsWindow</c> property as a design writes it.
    /// </summary>
    public TSelf DragsWindow(string authored) => Set(DesignVocabulary.Common.DragsWindow, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>name</c> property as a design writes it.
    /// </summary>
    public TSelf Name(string authored) => Set(DesignVocabulary.Common.Name, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>name</c> property.
    /// </summary>
    public TSelf Name(PartValue<string> value) => Set(DesignVocabulary.Common.Name, value);
}
