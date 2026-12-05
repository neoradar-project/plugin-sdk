using System.Collections.Generic;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents one layer of paint: a colour, a pattern, a gradient or an image.
/// </summary>
public abstract record WrittenPaint
{
    private WrittenPaint()
    {
    }

    /// <summary>
    /// Represents a flat colour.
    /// </summary>
    public sealed record Colour(PartValue<RgbaColor> Value) : WrittenPaint;

    /// <summary>
    /// Represents a pattern the pane declares.
    /// </summary>
    /// <param name="Name">A pattern's name in the pane.</param>
    public sealed record Pattern(PartValue<string> Name) : WrittenPaint;

    /// <summary>
    /// Represents a gradient.
    /// </summary>
    /// <param name="Angle">In degrees, where 0 runs left to right.</param>
    public sealed record Gradient(PartValue<GradientKind> Kind, PartValue<double> Angle, IReadOnlyList<WrittenGradientStop> Stops) : WrittenPaint;

    /// <summary>
    /// Represents an image the pane hands over.
    /// </summary>
    /// <param name="AssetPath">The image's path under <c>assets/</c>.</param>
    public sealed record Image(PartValue<string> AssetPath, PartValue<PaintImageFit> Fit, PartValue<ImageSampling> Sampling) : WrittenPaint;
}

/// <summary>
/// Represents one stop of a gradient.
/// </summary>
/// <param name="At">0 to 1 along the gradient.</param>
public sealed record WrittenGradientStop(PartValue<double> At, PartValue<RgbaColor> Colour);

/// <summary>
/// Represents one border of a part, drawn from the outside in with the others.
/// </summary>
/// <param name="Colour">Null draws nothing.</param>
public sealed record WrittenBorder(
    PartValue<Edges> Width,
    PartValue<RgbaColor>? Colour,
    PartValue<BorderLine> Line,
    PartValue<Length> DashOn,
    PartValue<Length> DashOff,
    PartValue<Length> Inset,
    PartValue<BorderJoin> Join)
{
    /// <summary>
    /// Creates a border whose fields left out take their defaults: no width or colour, a solid line, no dash or inset, sides that run full.
    /// </summary>
    public static WrittenBorder Of(
        PartValue<Edges>? width = null,
        PartValue<RgbaColor>? colour = null,
        PartValue<BorderLine>? line = null,
        PartValue<Length>? dashOn = null,
        PartValue<Length>? dashOff = null,
        PartValue<Length>? inset = null,
        PartValue<BorderJoin>? join = null)
        => new(
            width ?? default(Edges),
            colour,
            line ?? BorderLine.Solid,
            dashOn ?? default(Length),
            dashOff ?? default(Length),
            inset ?? default(Length),
            join ?? BorderJoin.SidesRunFull);
}

/// <summary>
/// Represents a part's bevelled edge.
/// </summary>
/// <param name="Light">Null draws nothing, as for <paramref name="Dark"/>.</param>
public sealed record WrittenBevel(
    PartValue<BevelStyle> Style,
    PartValue<RgbaColor>? Light,
    PartValue<RgbaColor>? Dark,
    PartValue<Length> LightWidth,
    PartValue<Length> DarkWidth,
    PartValue<BevelJoin> Join)
{
    /// <summary>
    /// Creates a bevel whose fields left out take their defaults: raised, no colours, no widths, light last.
    /// </summary>
    public static WrittenBevel Of(
        PartValue<BevelStyle>? style = null,
        PartValue<RgbaColor>? light = null,
        PartValue<RgbaColor>? dark = null,
        PartValue<Length>? lightWidth = null,
        PartValue<Length>? darkWidth = null,
        PartValue<BevelJoin>? join = null)
        => new(
            style ?? BevelStyle.Raised,
            light,
            dark,
            lightWidth ?? default(Length),
            darkWidth ?? default(Length),
            join ?? BevelJoin.LightLast);
}

/// <summary>
/// Represents one shadow of a part.
/// </summary>
/// <param name="Colour">Null draws nothing.</param>
public sealed record WrittenShadow(
    PartValue<Length> X,
    PartValue<Length> Y,
    PartValue<Length> Blur,
    PartValue<Length> Spread,
    PartValue<RgbaColor>? Colour,
    PartValue<bool> Inset)
{
    /// <summary>
    /// Creates a shadow whose fields left out take their defaults: no offset, blur, spread or colour, and outside the part.
    /// </summary>
    public static WrittenShadow Of(
        PartValue<Length>? x = null,
        PartValue<Length>? y = null,
        PartValue<Length>? blur = null,
        PartValue<Length>? spread = null,
        PartValue<RgbaColor>? colour = null,
        PartValue<bool>? inset = null)
        => new(x ?? default(Length), y ?? default(Length), blur ?? default(Length), spread ?? default(Length), colour, inset ?? false);
}

/// <summary>
/// Represents one run of a text, where a null field takes the text's own value and the opacity is the run's alone.
/// </summary>
public sealed record WrittenSpan(
    PartValue<string> Content,
    PartValue<double> Opacity,
    PartValue<RgbaColor>? Colour = null,
    PartValue<string>? Face = null,
    PartValue<double>? Size = null,
    PartValue<TextWeight>? Weight = null,
    PartValue<TextCase>? Case = null);
