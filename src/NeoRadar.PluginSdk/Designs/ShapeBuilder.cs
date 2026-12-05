using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a shape: a figure, a polygon or a path, stroked and filled.
/// </summary>
public sealed class ShapeBuilder : PartBuilder<ShapeBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public ShapeBuilder(string? id = null)
        : base("shape", id, isStateBlock: false)
    {
    }

    private ShapeBuilder()
        : base("shape", null, isStateBlock: true)
    {
    }

    /// <summary>
    /// Sets the points as pairs of x and y in the part's box, in DIP.
    /// </summary>
    public ShapeBuilder Points(params double[] numbers) => Points([.. numbers.Select(number => (PartValue<double>)number)]);

    /// <summary>
    /// Sets the points as pairs of x and y in the part's box.
    /// </summary>
    public ShapeBuilder Points(params PartValue<double>[] numbers) => Record("points", new RecordedPoints([.. numbers]));

    /// <summary>
    /// Sets the outline as SVG path data, for a <c>path</c>.
    /// </summary>
    public ShapeBuilder Points(string pathData) => Record("points", PartValue<string>.Of(pathData));

    /// <summary>
    /// Sets the stroke's dash lengths, in DIP.
    /// </summary>
    public ShapeBuilder Dash(params double[] lengths) => Dash([.. lengths.Select(length => (PartValue<Length>)new Length(length))]);

    /// <summary>
    /// Sets the stroke's dash lengths.
    /// </summary>
    public ShapeBuilder Dash(params PartValue<Length>[] lengths) => Record("dash", new RecordedList([.. lengths]));

    /// <summary>
    /// Sets the paint inside the shape.
    /// </summary>
    public ShapeBuilder ShapeFill(WrittenPaint paint) => Record("shapeFill", paint);

    /// <summary>
    /// Sets the paint inside the shape, a colour as a design writes it.
    /// </summary>
    public ShapeBuilder ShapeFill(string colour) => ShapeFill(new WrittenPaint.Colour(PartValue<RgbaColor>.Of(colour)));


    private protected override ShapeBuilder NewStateBlock() => new();

    /// <summary>
    /// Sets the <c>figure</c> property.
    /// </summary>
    public ShapeBuilder Figure(ShapeFigure value) => Set(DesignVocabulary.Shape.Figure, new PartValue<ShapeFigure>.Fixed(value));

    /// <summary>
    /// Sets the <c>figure</c> property.
    /// </summary>
    public ShapeBuilder Figure(PartValue<ShapeFigure> value) => Set(DesignVocabulary.Shape.Figure, value);

    /// <summary>
    /// Sets the <c>figure</c> property as a design writes it.
    /// </summary>
    public ShapeBuilder Figure(string authored) => Set(DesignVocabulary.Shape.Figure, PartValue<ShapeFigure>.Of(authored));

    /// <summary>
    /// Sets the <c>stroke</c> property.
    /// </summary>
    public ShapeBuilder Stroke(RgbaColor value) => Set(DesignVocabulary.Shape.Stroke, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>stroke</c> property.
    /// </summary>
    public ShapeBuilder Stroke(PartValue<RgbaColor> value) => Set(DesignVocabulary.Shape.Stroke, value);

    /// <summary>
    /// Sets the <c>stroke</c> property as a design writes it.
    /// </summary>
    public ShapeBuilder Stroke(string authored) => Set(DesignVocabulary.Shape.Stroke, PartValue<RgbaColor>.Of(authored));

    /// <summary>
    /// Sets the <c>strokeWidth</c> property.
    /// </summary>
    public ShapeBuilder StrokeWidth(Length value) => Set(DesignVocabulary.Shape.StrokeWidth, new PartValue<Length>.Fixed(value));

    /// <summary>
    /// Sets the <c>strokeWidth</c> property.
    /// </summary>
    public ShapeBuilder StrokeWidth(PartValue<Length> value) => Set(DesignVocabulary.Shape.StrokeWidth, value);

    /// <summary>
    /// Sets the <c>strokeWidth</c> property as a design writes it.
    /// </summary>
    public ShapeBuilder StrokeWidth(string authored) => Set(DesignVocabulary.Shape.StrokeWidth, PartValue<Length>.Of(authored));

    /// <summary>
    /// Sets the <c>cap</c> property.
    /// </summary>
    public ShapeBuilder Cap(StrokeCap value) => Set(DesignVocabulary.Shape.Cap, new PartValue<StrokeCap>.Fixed(value));

    /// <summary>
    /// Sets the <c>cap</c> property.
    /// </summary>
    public ShapeBuilder Cap(PartValue<StrokeCap> value) => Set(DesignVocabulary.Shape.Cap, value);

    /// <summary>
    /// Sets the <c>cap</c> property as a design writes it.
    /// </summary>
    public ShapeBuilder Cap(string authored) => Set(DesignVocabulary.Shape.Cap, PartValue<StrokeCap>.Of(authored));

    /// <summary>
    /// Sets the <c>join</c> property.
    /// </summary>
    public ShapeBuilder Join(StrokeJoin value) => Set(DesignVocabulary.Shape.Join, new PartValue<StrokeJoin>.Fixed(value));

    /// <summary>
    /// Sets the <c>join</c> property.
    /// </summary>
    public ShapeBuilder Join(PartValue<StrokeJoin> value) => Set(DesignVocabulary.Shape.Join, value);

    /// <summary>
    /// Sets the <c>join</c> property as a design writes it.
    /// </summary>
    public ShapeBuilder Join(string authored) => Set(DesignVocabulary.Shape.Join, PartValue<StrokeJoin>.Of(authored));

    /// <summary>
    /// Sets the <c>edges</c> property.
    /// </summary>
    public ShapeBuilder Edges(EdgeSmoothing value) => Set(DesignVocabulary.Shape.Edges, new PartValue<EdgeSmoothing>.Fixed(value));

    /// <summary>
    /// Sets the <c>edges</c> property.
    /// </summary>
    public ShapeBuilder Edges(PartValue<EdgeSmoothing> value) => Set(DesignVocabulary.Shape.Edges, value);

    /// <summary>
    /// Sets the <c>edges</c> property as a design writes it.
    /// </summary>
    public ShapeBuilder Edges(string authored) => Set(DesignVocabulary.Shape.Edges, PartValue<EdgeSmoothing>.Of(authored));
}
