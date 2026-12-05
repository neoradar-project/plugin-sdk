using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a list cell's item written in full, as a package's tag item is.
/// </summary>
/// <remarks>Each text field is written as the package writes it: a key, a token, a rule or text.</remarks>
public sealed record TagItem
{
    /// <summary>
    /// Gets the item, as the tag item vocabulary names it.
    /// </summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the value shown, as a design writes it.
    /// </summary>
    public string? Value { get; init; }

    /// <summary>
    /// Gets what is shown while the value reads empty.
    /// </summary>
    public string? Placeholder { get; init; }

    /// <summary>
    /// Gets the text before the value.
    /// </summary>
    public string? Prefix { get; init; }

    /// <summary>
    /// Gets the text after the value.
    /// </summary>
    public string? Suffix { get; init; }

    /// <summary>
    /// Gets the most characters shown.
    /// </summary>
    public string? Truncate { get; init; }

    /// <summary>
    /// Gets the format the value is shown in.
    /// </summary>
    public string? Format { get; init; }

    /// <summary>
    /// Gets the text shown for each value.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Mapping { get; init; }

    /// <summary>
    /// Gets the width the value is padded to with zeros on the left.
    /// </summary>
    public string? PadWithZeroLeft { get; init; }

    /// <summary>
    /// Gets the width the value is padded to with zeros on the right.
    /// </summary>
    public string? PadWithZeroRight { get; init; }

    /// <summary>
    /// Gets the size of the text.
    /// </summary>
    public string? FontSize { get; init; }

    /// <summary>
    /// Gets the weight of the text.
    /// </summary>
    public string? FontWeight { get; init; }

    /// <summary>
    /// Gets the extra weight of the text.
    /// </summary>
    public string? TextWeight { get; init; }

    /// <summary>
    /// Gets the sharpness of the text.
    /// </summary>
    public string? TextSharpness { get; init; }

    /// <summary>
    /// Gets the group of tag items toggled together.
    /// </summary>
    public string? ToggleGroup { get; init; }

    /// <summary>
    /// Gets the face of the text.
    /// </summary>
    public string? FontFamily { get; init; }

    /// <summary>
    /// Gets the alignment of the text.
    /// </summary>
    public string? TextAlign { get; init; }

    /// <summary>
    /// Gets the height of the line.
    /// </summary>
    public string? LineHeight { get; init; }

    /// <summary>
    /// Gets the colour of the text.
    /// </summary>
    public string? Color { get; init; }

    /// <summary>
    /// Gets the colour behind the text.
    /// </summary>
    public string? BackgroundColor { get; init; }

    /// <summary>
    /// Gets the colour of the text in the blink's other phase.
    /// </summary>
    public string? BlinkColor { get; init; }

    /// <summary>
    /// Gets the colour behind the text in the blink's other phase.
    /// </summary>
    public string? BackgroundBlinkColor { get; init; }

    /// <summary>
    /// Gets the condition under which the item is drawn.
    /// </summary>
    public Condition? ApplyWhen { get; init; }

    /// <summary>
    /// Gets the room around the text.
    /// </summary>
    public string? Padding { get; init; }

    /// <summary>
    /// Gets whether a separator is drawn before the item.
    /// </summary>
    public bool SeparatorBefore { get; init; } = true;

    /// <summary>
    /// Gets whether a number shows its sign.
    /// </summary>
    public string? ShowPlusMinus { get; init; }

    /// <summary>
    /// Gets the action a left click runs.
    /// </summary>
    public string? LeftClick { get; init; }

    /// <summary>
    /// Gets the action a right click runs.
    /// </summary>
    public string? RightClick { get; init; }

    /// <summary>
    /// Gets the action a double click runs.
    /// </summary>
    public string? DoubleClick { get; init; }

    /// <summary>
    /// Gets the action a middle click runs.
    /// </summary>
    public string? MiddleClick { get; init; }

    /// <summary>
    /// Gets the action a left drag runs.
    /// </summary>
    public string? LeftDrag { get; init; }
}
