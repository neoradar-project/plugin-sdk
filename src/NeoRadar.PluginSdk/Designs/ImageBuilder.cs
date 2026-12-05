using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds an image: an icon or an image the pane hands over.
/// </summary>
public sealed class ImageBuilder : PartBuilder<ImageBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public ImageBuilder(string? id = null)
        : base("image", id, isStateBlock: false)
    {
    }

    private ImageBuilder()
        : base("image", null, isStateBlock: true)
    {
    }


    private protected override ImageBuilder NewStateBlock() => new();

    /// <summary>
    /// Sets the <c>source</c> property.
    /// </summary>
    public ImageBuilder Source(ImageSource value) => Set(DesignVocabulary.Image.Source, new PartValue<ImageSource>.Fixed(value));

    /// <summary>
    /// Sets the <c>source</c> property.
    /// </summary>
    public ImageBuilder Source(PartValue<ImageSource> value) => Set(DesignVocabulary.Image.Source, value);

    /// <summary>
    /// Sets the <c>source</c> property as a design writes it.
    /// </summary>
    public ImageBuilder Source(string authored) => Set(DesignVocabulary.Image.Source, PartValue<ImageSource>.Of(authored));

    /// <summary>
    /// Sets the <c>color</c> property.
    /// </summary>
    public ImageBuilder Color(RgbaColor value) => Set(DesignVocabulary.Image.Color, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>color</c> property.
    /// </summary>
    public ImageBuilder Color(PartValue<RgbaColor> value) => Set(DesignVocabulary.Image.Color, value);

    /// <summary>
    /// Sets the <c>color</c> property as a design writes it.
    /// </summary>
    public ImageBuilder Color(string authored) => Set(DesignVocabulary.Image.Color, PartValue<RgbaColor>.Of(authored));

    /// <summary>
    /// Sets the <c>fit</c> property.
    /// </summary>
    public ImageBuilder Fit(ImageFit value) => Set(DesignVocabulary.Image.Fit, new PartValue<ImageFit>.Fixed(value));

    /// <summary>
    /// Sets the <c>fit</c> property.
    /// </summary>
    public ImageBuilder Fit(PartValue<ImageFit> value) => Set(DesignVocabulary.Image.Fit, value);

    /// <summary>
    /// Sets the <c>fit</c> property as a design writes it.
    /// </summary>
    public ImageBuilder Fit(string authored) => Set(DesignVocabulary.Image.Fit, PartValue<ImageFit>.Of(authored));

    /// <summary>
    /// Sets the <c>sampling</c> property.
    /// </summary>
    public ImageBuilder Sampling(ImageSampling value) => Set(DesignVocabulary.Image.Sampling, new PartValue<ImageSampling>.Fixed(value));

    /// <summary>
    /// Sets the <c>sampling</c> property.
    /// </summary>
    public ImageBuilder Sampling(PartValue<ImageSampling> value) => Set(DesignVocabulary.Image.Sampling, value);

    /// <summary>
    /// Sets the <c>sampling</c> property as a design writes it.
    /// </summary>
    public ImageBuilder Sampling(string authored) => Set(DesignVocabulary.Image.Sampling, PartValue<ImageSampling>.Of(authored));

    /// <summary>
    /// Sets the <c>edges</c> property.
    /// </summary>
    public ImageBuilder Edges(EdgeSmoothing value) => Set(DesignVocabulary.Image.Edges, new PartValue<EdgeSmoothing>.Fixed(value));

    /// <summary>
    /// Sets the <c>edges</c> property.
    /// </summary>
    public ImageBuilder Edges(PartValue<EdgeSmoothing> value) => Set(DesignVocabulary.Image.Edges, value);

    /// <summary>
    /// Sets the <c>edges</c> property as a design writes it.
    /// </summary>
    public ImageBuilder Edges(string authored) => Set(DesignVocabulary.Image.Edges, PartValue<EdgeSmoothing>.Of(authored));
}
