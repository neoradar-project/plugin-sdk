using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a box: a part that lays out its children.
/// </summary>
public sealed class BoxBuilder : PartBuilder<BoxBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public BoxBuilder(string? id = null)
        : base("box", id, isStateBlock: false)
    {
    }

    private BoxBuilder()
        : base("box", null, isStateBlock: true)
    {
    }

    /// <summary>
    /// Sets how the box lays out its children.
    /// </summary>
    public BoxBuilder Layout(BoxLayout layout)
    {
        Recorded.Fixed.Add(new("layout", layout));
        return this;
    }

    /// <summary>
    /// Adds children in the order given, where a null is an empty slot and is left out.
    /// </summary>
    public BoxBuilder Children(params PartBuilder?[] children)
    {
        Recorded.Children.AddRange(children.OfType<PartBuilder>().Select(child => child.Recorded));
        return this;
    }

    /// <summary>
    /// Sets the same gap between rows and between columns.
    /// </summary>
    public BoxBuilder Gap(Length both) => Gap(both, both);

    /// <summary>
    /// Sets the same gap between rows and between columns.
    /// </summary>
    public BoxBuilder Gap(PartValue<Length> both) => Gap(both, both);

    /// <summary>
    /// Sets the same gap between rows and between columns as a design writes it.
    /// </summary>
    public BoxBuilder Gap(string authored) => Gap(PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the gap between rows and the gap between columns.
    /// </summary>
    public BoxBuilder Gap(PartValue<Length> rows, PartValue<Length> columns) => Record("gap", new RecordedGap(rows, columns));

    /// <summary>
    /// Sets the grid's column tracks.
    /// </summary>
    public BoxBuilder Columns(params PartSize[] tracks) => Columns([.. tracks.Select(track => (PartValue<PartSize>)track)]);

    /// <summary>
    /// Sets the grid's column tracks as a design writes them.
    /// </summary>
    public BoxBuilder Columns(params string[] tracks) => Columns([.. tracks.Select(PartValue<PartSize>.Of)]);

    /// <summary>
    /// Sets the grid's column tracks.
    /// </summary>
    public BoxBuilder Columns(params PartValue<PartSize>[] tracks) => Record("columns", new RecordedList([.. tracks]));

    /// <summary>
    /// Sets the grid's row tracks.
    /// </summary>
    public BoxBuilder Rows(params PartSize[] tracks) => Rows([.. tracks.Select(track => (PartValue<PartSize>)track)]);

    /// <summary>
    /// Sets the grid's row tracks as a design writes them.
    /// </summary>
    public BoxBuilder Rows(params string[] tracks) => Rows([.. tracks.Select(PartValue<PartSize>.Of)]);

    /// <summary>
    /// Sets the grid's row tracks.
    /// </summary>
    public BoxBuilder Rows(params PartValue<PartSize>[] tracks) => Record("rows", new RecordedList([.. tracks]));

    /// <summary>
    /// Draws children that give way past their compact form in a popup the button opens, a column in the named style.
    /// </summary>
    /// <param name="button">The id of one of this box's own children, drawn only while something has been removed.</param>
    public BoxBuilder Overflow(string button, string popupStyle)
    {
        Recorded.Fixed.Add(new("overflow", new RecordedOverflow(button, popupStyle)));
        return this;
    }


    private protected override BoxBuilder NewStateBlock() => new();
}
