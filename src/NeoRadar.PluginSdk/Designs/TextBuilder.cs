using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a text: one run, or several spans, drawing its tag item, else its spans, else its content.
/// </summary>
public sealed class TextBuilder : PartBuilder<TextBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public TextBuilder(string? id = null)
        : base("text", id)
    {
    }

    private TextBuilder()
        : base("text", null)
    {
    }

    /// <summary>
    /// Sets a list cell's item, written in full.
    /// </summary>
    public TextBuilder TagItem(TagItem item) => Record("tagItem", new RecordedTagItemBlock(item));

    /// <summary>
    /// Sets the item of a column of the pane's own list, by the column's name as a design writes it.
    /// </summary>
    public TextBuilder TagItem(string column) => Record("tagItem", new RecordedTagItemColumn(PartValue<string>.Of(column)));

    /// <summary>
    /// Sets spans drawn in order on one baseline, where a span's unset field takes the text's own value.
    /// </summary>
    public TextBuilder Spans(params WrittenSpan[] spans) => Record("spans", new RecordedList([.. spans]));

    private protected override TextBuilder NewStateBlock() => new();

    /// <summary>
    /// Sets the <c>content</c> property as a design writes it.
    /// </summary>
    public TextBuilder Content(string authored) => Set(DesignVocabulary.Text.Content, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>content</c> property.
    /// </summary>
    public TextBuilder Content(PartValue<string> value) => Set(DesignVocabulary.Text.Content, value);

    /// <summary>
    /// Sets the <c>placeholder</c> property as a design writes it.
    /// </summary>
    public TextBuilder Placeholder(string authored) => Set(DesignVocabulary.Text.Placeholder, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>placeholder</c> property.
    /// </summary>
    public TextBuilder Placeholder(PartValue<string> value) => Set(DesignVocabulary.Text.Placeholder, value);

    /// <summary>
    /// Sets the <c>color</c> property.
    /// </summary>
    public TextBuilder Color(RgbaColor value) => Set(DesignVocabulary.Text.Color, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>color</c> property.
    /// </summary>
    public TextBuilder Color(PartValue<RgbaColor> value) => Set(DesignVocabulary.Text.Color, value);

    /// <summary>
    /// Sets the <c>color</c> property as a design writes it.
    /// </summary>
    public TextBuilder Color(string authored) => Set(DesignVocabulary.Text.Color, PartValue<RgbaColor>.Of(authored));

    /// <summary>
    /// Sets the <c>font</c> property as a design writes it.
    /// </summary>
    public TextBuilder Font(string authored) => Set(DesignVocabulary.Text.Font, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>font</c> property.
    /// </summary>
    public TextBuilder Font(PartValue<string> value) => Set(DesignVocabulary.Text.Font, value);

    /// <summary>
    /// Sets the <c>size</c> property.
    /// </summary>
    public TextBuilder Size(double value) => Set(DesignVocabulary.Text.Size, new PartValue<double>.Fixed(value));

    /// <summary>
    /// Sets the <c>size</c> property.
    /// </summary>
    public TextBuilder Size(PartValue<double> value) => Set(DesignVocabulary.Text.Size, value);

    /// <summary>
    /// Sets the <c>size</c> property as a design writes it.
    /// </summary>
    public TextBuilder Size(string authored) => Set(DesignVocabulary.Text.Size, PartValue<double>.Of(authored));

    /// <summary>
    /// Sets the <c>weight</c> property.
    /// </summary>
    public TextBuilder Weight(TextWeight value) => Set(DesignVocabulary.Text.Weight, new PartValue<TextWeight>.Fixed(value));

    /// <summary>
    /// Sets the <c>weight</c> property.
    /// </summary>
    public TextBuilder Weight(PartValue<TextWeight> value) => Set(DesignVocabulary.Text.Weight, value);

    /// <summary>
    /// Sets the <c>weight</c> property as a design writes it.
    /// </summary>
    public TextBuilder Weight(string authored) => Set(DesignVocabulary.Text.Weight, PartValue<TextWeight>.Of(authored));

    /// <summary>
    /// Sets the <c>case</c> property.
    /// </summary>
    public TextBuilder Case(TextCase value) => Set(DesignVocabulary.Text.Case, new PartValue<TextCase>.Fixed(value));

    /// <summary>
    /// Sets the <c>case</c> property.
    /// </summary>
    public TextBuilder Case(PartValue<TextCase> value) => Set(DesignVocabulary.Text.Case, value);

    /// <summary>
    /// Sets the <c>case</c> property as a design writes it.
    /// </summary>
    public TextBuilder Case(string authored) => Set(DesignVocabulary.Text.Case, PartValue<TextCase>.Of(authored));

    /// <summary>
    /// Sets the <c>spacing</c> property.
    /// </summary>
    public TextBuilder Spacing(TextSpacing value) => Set(DesignVocabulary.Text.Spacing, new PartValue<TextSpacing>.Fixed(value));

    /// <summary>
    /// Sets the <c>spacing</c> property.
    /// </summary>
    public TextBuilder Spacing(PartValue<TextSpacing> value) => Set(DesignVocabulary.Text.Spacing, value);

    /// <summary>
    /// Sets the <c>spacing</c> property as a design writes it.
    /// </summary>
    public TextBuilder Spacing(string authored) => Set(DesignVocabulary.Text.Spacing, PartValue<TextSpacing>.Of(authored));

    /// <summary>
    /// Sets the <c>lineHeight</c> property.
    /// </summary>
    public TextBuilder LineHeight(TextLineHeight value) => Set(DesignVocabulary.Text.LineHeight, new PartValue<TextLineHeight>.Fixed(value));

    /// <summary>
    /// Sets the <c>lineHeight</c> property.
    /// </summary>
    public TextBuilder LineHeight(PartValue<TextLineHeight> value) => Set(DesignVocabulary.Text.LineHeight, value);

    /// <summary>
    /// Sets the <c>lineHeight</c> property as a design writes it.
    /// </summary>
    public TextBuilder LineHeight(string authored) => Set(DesignVocabulary.Text.LineHeight, PartValue<TextLineHeight>.Of(authored));

    /// <summary>
    /// Sets the <c>textAlign</c> property.
    /// </summary>
    public TextBuilder TextAlign(TextAlign value) => Set(DesignVocabulary.Text.TextAlign, new PartValue<TextAlign>.Fixed(value));

    /// <summary>
    /// Sets the <c>textAlign</c> property.
    /// </summary>
    public TextBuilder TextAlign(PartValue<TextAlign> value) => Set(DesignVocabulary.Text.TextAlign, value);

    /// <summary>
    /// Sets the <c>textAlign</c> property as a design writes it.
    /// </summary>
    public TextBuilder TextAlign(string authored) => Set(DesignVocabulary.Text.TextAlign, PartValue<TextAlign>.Of(authored));

    /// <summary>
    /// Sets the <c>baseline</c> property.
    /// </summary>
    public TextBuilder Baseline(TextBaseline value) => Set(DesignVocabulary.Text.Baseline, new PartValue<TextBaseline>.Fixed(value));

    /// <summary>
    /// Sets the <c>baseline</c> property.
    /// </summary>
    public TextBuilder Baseline(PartValue<TextBaseline> value) => Set(DesignVocabulary.Text.Baseline, value);

    /// <summary>
    /// Sets the <c>baseline</c> property as a design writes it.
    /// </summary>
    public TextBuilder Baseline(string authored) => Set(DesignVocabulary.Text.Baseline, PartValue<TextBaseline>.Of(authored));

    /// <summary>
    /// Sets the <c>alignBy</c> property.
    /// </summary>
    public TextBuilder AlignBy(TextAlignBy value) => Set(DesignVocabulary.Text.AlignBy, new PartValue<TextAlignBy>.Fixed(value));

    /// <summary>
    /// Sets the <c>alignBy</c> property.
    /// </summary>
    public TextBuilder AlignBy(PartValue<TextAlignBy> value) => Set(DesignVocabulary.Text.AlignBy, value);

    /// <summary>
    /// Sets the <c>alignBy</c> property as a design writes it.
    /// </summary>
    public TextBuilder AlignBy(string authored) => Set(DesignVocabulary.Text.AlignBy, PartValue<TextAlignBy>.Of(authored));

    /// <summary>
    /// Sets the <c>snap</c> property.
    /// </summary>
    public TextBuilder Snap(TextSnap value) => Set(DesignVocabulary.Text.Snap, new PartValue<TextSnap>.Fixed(value));

    /// <summary>
    /// Sets the <c>snap</c> property.
    /// </summary>
    public TextBuilder Snap(PartValue<TextSnap> value) => Set(DesignVocabulary.Text.Snap, value);

    /// <summary>
    /// Sets the <c>snap</c> property as a design writes it.
    /// </summary>
    public TextBuilder Snap(string authored) => Set(DesignVocabulary.Text.Snap, PartValue<TextSnap>.Of(authored));

    /// <summary>
    /// Sets the <c>wrap</c> property.
    /// </summary>
    public TextBuilder Wrap(TextWrap value) => Set(DesignVocabulary.Text.Wrap, new PartValue<TextWrap>.Fixed(value));

    /// <summary>
    /// Sets the <c>wrap</c> property.
    /// </summary>
    public TextBuilder Wrap(PartValue<TextWrap> value) => Set(DesignVocabulary.Text.Wrap, value);

    /// <summary>
    /// Sets the <c>wrap</c> property as a design writes it.
    /// </summary>
    public TextBuilder Wrap(string authored) => Set(DesignVocabulary.Text.Wrap, PartValue<TextWrap>.Of(authored));

    /// <summary>
    /// Sets the <c>trim</c> property.
    /// </summary>
    public TextBuilder Trim(TextTrim value) => Set(DesignVocabulary.Text.Trim, new PartValue<TextTrim>.Fixed(value));

    /// <summary>
    /// Sets the <c>trim</c> property.
    /// </summary>
    public TextBuilder Trim(PartValue<TextTrim> value) => Set(DesignVocabulary.Text.Trim, value);

    /// <summary>
    /// Sets the <c>trim</c> property as a design writes it.
    /// </summary>
    public TextBuilder Trim(string authored) => Set(DesignVocabulary.Text.Trim, PartValue<TextTrim>.Of(authored));

    /// <summary>
    /// Sets the <c>maxLines</c> property.
    /// </summary>
    public TextBuilder MaxLines(int value) => Set(DesignVocabulary.Text.MaxLines, new PartValue<int>.Fixed(value));

    /// <summary>
    /// Sets the <c>maxLines</c> property.
    /// </summary>
    public TextBuilder MaxLines(PartValue<int> value) => Set(DesignVocabulary.Text.MaxLines, value);

    /// <summary>
    /// Sets the <c>maxLines</c> property as a design writes it.
    /// </summary>
    public TextBuilder MaxLines(string authored) => Set(DesignVocabulary.Text.MaxLines, PartValue<int>.Of(authored));

    /// <summary>
    /// Sets the <c>smoothing</c> property.
    /// </summary>
    public TextBuilder Smoothing(TextSmoothing value) => Set(DesignVocabulary.Text.Smoothing, new PartValue<TextSmoothing>.Fixed(value));

    /// <summary>
    /// Sets the <c>smoothing</c> property.
    /// </summary>
    public TextBuilder Smoothing(PartValue<TextSmoothing> value) => Set(DesignVocabulary.Text.Smoothing, value);

    /// <summary>
    /// Sets the <c>smoothing</c> property as a design writes it.
    /// </summary>
    public TextBuilder Smoothing(string authored) => Set(DesignVocabulary.Text.Smoothing, PartValue<TextSmoothing>.Of(authored));

    /// <summary>
    /// Sets the <c>selectable</c> property.
    /// </summary>
    public TextBuilder Selectable(bool value) => Set(DesignVocabulary.Text.Selectable, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>selectable</c> property.
    /// </summary>
    public TextBuilder Selectable(PartValue<bool> value) => Set(DesignVocabulary.Text.Selectable, value);

    /// <summary>
    /// Sets the <c>selectable</c> property as a design writes it.
    /// </summary>
    public TextBuilder Selectable(string authored) => Set(DesignVocabulary.Text.Selectable, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>links</c> property: web addresses in the text open in the browser on a click.
    /// </summary>
    public TextBuilder Links(bool value) => Set(DesignVocabulary.Text.Links, new PartValue<bool>.Fixed(value));

    /// <summary>
    /// Sets the <c>links</c> property.
    /// </summary>
    public TextBuilder Links(PartValue<bool> value) => Set(DesignVocabulary.Text.Links, value);

    /// <summary>
    /// Sets the <c>links</c> property as a design writes it.
    /// </summary>
    public TextBuilder Links(string authored) => Set(DesignVocabulary.Text.Links, PartValue<bool>.Of(authored));

    /// <summary>
    /// Sets the <c>linkColor</c> property.
    /// </summary>
    public TextBuilder LinkColor(RgbaColor value) => Set(DesignVocabulary.Text.LinkColor, new PartValue<RgbaColor>.Fixed(value));

    /// <summary>
    /// Sets the <c>linkColor</c> property.
    /// </summary>
    public TextBuilder LinkColor(PartValue<RgbaColor> value) => Set(DesignVocabulary.Text.LinkColor, value);

    /// <summary>
    /// Sets the <c>linkColor</c> property as a design writes it: a colour, or a token or theme colour by name.
    /// </summary>
    public TextBuilder LinkColor(string authored) => Set(DesignVocabulary.Text.LinkColor, PartValue<RgbaColor>.Of(authored));
}
