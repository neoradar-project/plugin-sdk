using System.Collections.Generic;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

// A part, a style or a state block as its builder calls left it, in call order; the client checks every value.
internal sealed class RecordedPart(string block, string? id)
{
    public string Block { get; } = block;

    public string? Id { get; } = id;

    // The name of each slot the part was made to fill, for the client to check as it checks a slot's name in process.
    public List<string> Slots { get; } = [];

    // Each call's names, as one call is one member.
    public List<string[]> Styles { get; } = [];

    public List<KeyValuePair<string, Condition>> States { get; } = [];

    public List<KeyValuePair<DesignEvent, string>> Events { get; } = [];

    // Each value as the builder was given it: a WrittenValue, or one of the Recorded composites below.
    public List<KeyValuePair<string, object>> Values { get; } = [];

    public List<KeyValuePair<RecordedTest, RecordedPart>> Blocks { get; } = [];

    public List<RecordedPart> Children { get; } = [];

    // A repeat's template, header, group, footer and empty parts, and a scroll's child, by the method that set it.
    public List<KeyValuePair<string, RecordedPart>> Roles { get; } = [];

    // A use's slot parts, by slot name, in call order.
    public List<KeyValuePair<string, RecordedPart>> SlotParts { get; } = [];

    // What never varies: a box's layout and overflow, a repeat's source, a use's pane or component, the part of its input a child draws.
    public List<KeyValuePair<string, object>> Fixed { get; } = [];
}

// A built-in state or one of the part's own, of the part or of the nearest ancestor with the id.
internal sealed record RecordedTest(DesignState? BuiltIn, string? AuthorState, string? Ancestor);

internal sealed record RecordedList(IReadOnlyList<object> Items);

internal sealed record RecordedGap(PartValue<Length> Rows, PartValue<Length> Columns)
{
    // Given as one value, which the client checks once and, refused, leaves unset.
    public bool IsOne { get; private init; }

    public static RecordedGap Of(PartValue<Length> both) => new(both, both) { IsOne = true };
}

internal sealed record RecordedAnchor(string To, PartValue<AnchorEdge> Edge, PartValue<Length> Offset);

internal sealed record RecordedHitInset(PartValue<Edges> Inset);

internal sealed record RecordedTooltipText(PartValue<string> Text);

internal sealed record RecordedTooltipPane(PaneReference Pane);

internal sealed record RecordedTagItemColumn(PartValue<string> Column);

internal sealed record RecordedTagItemBlock(TagItem Item);

internal sealed record RecordedPoints(IReadOnlyList<PartValue<double>> Numbers);

internal sealed record RecordedApplies(Condition Holds);

internal sealed record RecordedOverflow(string Button, string PopupStyle);

internal sealed record RecordedScrollBar(
    PartValue<Length>? Width,
    PartValue<bool>? Outside,
    PartValue<bool>? AutoHide,
    RecordedPart? Track,
    RecordedPart? Thumb,
    PartValue<Length>? ThumbMinLength,
    RecordedPart? Arrows,
    PartValue<Length>? ArrowLength,
    PartValue<RgbaColor>? ArrowGlyphColor = null,
    PartValue<Length>? ArrowGlyphWidth = null,
    PartValue<Length>? ArrowGlyphLength = null,
    PartValue<RgbaColor>? ArrowGlyphIdleColor = null,
    PartValue<bool>? ShowsIdle = null);
