using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

// A built pane as the client's reader replays it: compact UTF-8 JSON, members in the order the reader's golden file fixes.
internal static class WritePaneSubmission
{
    private const string FixedMember = "=";
    private const string FitWord = "fit";
    private const string FillWord = "fill";
    private const string WeightedFillPrefix = "fill:";
    private const string AutoWord = "auto";
    private const string NaturalWord = "natural";
    private const string GridWord = "grid";
    private const string BoxWord = "box";
    private const string NoneWord = "none";
    private const string IconPrefix = "icon:";
    private const string KeyPrefix = "key:";
    private const string AltitudeMode = "altitude";
    private const string FlightLevelMode = "flightLevel";
    private const string SavedWord = "saved";
    private const string PointerWord = "pointer";
    private const string UnderPrefix = "under:";
    private const string ScreenPrefix = "screen:";
    private const string DevicePixelSuffix = "px";
    private const string ZeroAdvanceSuffix = "ch";
    private const int DefaultHatchAngle = 45;
    private const string SlotMember = "slot";
    private const string MenusMember = "menus";

    // A bar part's own style name, for its findings alone; "style" names the styles it applies and "name" is its accessible name.
    private const string BarPartNameMember = "styleName";

    // Past this many parts deep the client refuses the pane whole; a part held inside itself stops here too.
    private const int DeepestPart = 64;

    private static readonly string[] s_ownMembers = ["layout", "overflow", "source", "pane", "component", "part"];

    private static readonly string[] s_roles = ["template", "header", "footer", "empty", "group"];

    private static readonly JsonWriterOptions s_options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static byte[] Write(PaneBuilder pane)
    {
        ArrayBufferWriter<byte> buffer = new();
        using (Utf8JsonWriter writer = new(buffer, s_options))
            Envelope(writer, pane);

        return buffer.WrittenSpan.ToArray();
    }

    /// <summary>A menu no pane carries: the submission names no pane and holds the one menu.</summary>
    public static byte[] WriteMenu(MenuBuilder menu)
    {
        ArrayBufferWriter<byte> buffer = new();
        using (Utf8JsonWriter writer = new(buffer, s_options))
        {
            writer.WriteStartObject();
            writer.WriteStartObject(MenusMember);
            Menu(writer, menu);
            writer.WriteEndObject();
            writer.WriteEndObject();
        }

        return buffer.WrittenSpan.ToArray();
    }

    private static void Envelope(Utf8JsonWriter writer, PaneBuilder pane)
    {
        writer.WriteStartObject();
        writer.WriteString("reference", pane.Reference.ToString());
        if (pane.WrittenContract is string contract && contract != pane.Reference.Contract) writer.WriteString("contract", contract);

        if (pane.Tokens.Count > 0)
        {
            writer.WriteStartObject("tokens");
            foreach (KeyValuePair<string, TokenValue> token in pane.Tokens)
            {
                writer.WritePropertyName(token.Key);
                Token(writer, token.Value);
            }

            writer.WriteEndObject();
        }

        if (pane.Patterns.Count > 0)
        {
            writer.WriteStartObject("patterns");
            foreach (RecordedPattern pattern in pane.Patterns)
                Pattern(writer, pattern);
            writer.WriteEndObject();
        }

        if (pane.RecordedStyles.Count > 0)
        {
            writer.WriteStartObject("styles");
            foreach (StyleBuilder style in pane.RecordedStyles)
            {
                writer.WritePropertyName(style.StyleName);
                Body(writer, style.Recorded, isPart: false);
            }

            writer.WriteEndObject();
        }

        if (pane.RecordedChoices is { Recorded.Count: > 0 } choices)
        {
            writer.WriteStartObject("choices");
            foreach (KeyValuePair<string, IReadOnlyList<string>> choice in choices.Recorded)
                Strings(writer, choice.Key, choice.Value);
            writer.WriteEndObject();
        }

        if (pane.Frame.Count > 0)
        {
            writer.WriteStartObject("frame");
            foreach (KeyValuePair<string, object> frame in pane.Frame)
                FrameValue(writer, frame.Key, frame.Value);
            writer.WriteEndObject();
        }

        if (pane.RecordedMenus.Count > 0)
        {
            writer.WriteStartObject(MenusMember);
            foreach (MenuBuilder menu in pane.RecordedMenus)
                Menu(writer, menu);
            writer.WriteEndObject();
        }

        if (pane.RootPart is RecordedPart root)
        {
            writer.WritePropertyName("root");
            Body(writer, root, isPart: true);
        }

        writer.WriteEndObject();
    }

    // A menu's entries in order, each an object whose first member names its kind, as a design file writes them.
    private static void Menu(Utf8JsonWriter writer, MenuBuilder menu)
    {
        writer.WriteStartObject(menu.Name);
        if (menu.RecordedMinWidth is Length minWidth)
            FrameValue(writer, "minWidth", minWidth);
        writer.WriteStartArray("entries");
        foreach (RecordedMenuEntry entry in menu.Entries)
        {
            writer.WriteStartObject();
            switch (entry)
            {
                case RecordedMenuEntry.Action action:
                    writer.WriteString("action", action.Reference);
                    Text(writer, "label", action.Label);
                    Text(writer, "icon", action.Icon);
                    EntryTerms(writer, action.Options, action.IsOn, action.IsEnabled);
                    break;
                case RecordedMenuEntry.Separator:
                    writer.WriteBoolean("separator", true);
                    break;
                case RecordedMenuEntry.Header header:
                    writer.WriteString("header", header.Label);
                    break;
                case RecordedMenuEntry.Note note:
                    writer.WriteString("note", note.Label);
                    EntryCondition(writer, "when", note.When);
                    break;
                case RecordedMenuEntry.Submenu submenu:
                    writer.WriteString("submenu", submenu.Menu);
                    Text(writer, "label", submenu.Label);
                    EntryCondition(writer, "when", submenu.When);
                    break;
                case RecordedMenuEntry.Generated generated:
                    writer.WriteString("generated", generated.Section);
                    Text(writer, "action", generated.Reference);
                    Text(writer, "label", generated.Label);
                    Text(writer, "groupBy", generated.GroupBy);
                    Text(writer, "groupSeparator", generated.GroupSeparator);
                    EntryTerms(writer, generated.Options, generated.IsOn, generated.IsEnabled);
                    Text(writer, "whenEmpty", generated.Options.WhenEmpty);
                    break;
                case RecordedMenuEntry.Value value:
                    writer.WriteString("value", value.Written);
                    writer.WriteString("action", value.Reference);
                    Text(writer, "label", value.Label);
                    EntryTerms(writer, value.Options, value.IsOn, value.IsEnabled);
                    break;
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    // What an entry asks beside its action: its conditions, then what its row does.
    private static void EntryTerms(Utf8JsonWriter writer, MenuEntryOptions options, Condition? isOn, Condition? isEnabled)
    {
        EntryCondition(writer, "when", options.When);
        EntryCondition(writer, "isOn", isOn);
        EntryCondition(writer, "isEnabled", isEnabled);
        if (options.Unavailable is UnavailableRow unavailable) FrameValue(writer, "unavailable", unavailable);
        Text(writer, "detail", options.Detail);
        if (options.KeepOpen) writer.WriteBoolean("keepOpen", true);
    }

    private static void EntryCondition(Utf8JsonWriter writer, string name, Condition? condition)
    {
        if (condition is null) return;

        writer.WritePropertyName(name);
        ConditionValue(writer, condition);
    }

    private static void Token(Utf8JsonWriter writer, TokenValue token)
    {
        switch (token)
        {
            case TokenValue.Number number:
                Fixed(writer, number.Value, plain: false);
                break;
            case TokenValue.Text text:
                writer.WriteStringValue(text.Value);
                break;
            case TokenValue.Channels channels when !IsFinite(channels.Value):
                Refused(writer, Number(double.NaN), plain: false);
                break;
            case TokenValue.Channels channels:
                writer.WriteStartArray();
                writer.WriteNumberValue(ByteOf(channels.Value.R));
                writer.WriteNumberValue(ByteOf(channels.Value.G));
                writer.WriteNumberValue(ByteOf(channels.Value.B));
                byte alpha = ByteOf(channels.Value.A);
                // An alpha of 0 or 1 is read as a fraction, so it is written as one.
                if (alpha < byte.MaxValue) writer.WriteNumberValue(alpha > 1 ? alpha : alpha / 255.0);
                writer.WriteEndArray();
                break;
        }
    }

    private static void Pattern(Utf8JsonWriter writer, RecordedPattern pattern)
    {
        writer.WriteStartObject(pattern.Name);
        switch (pattern)
        {
            case RecordedPattern.Tile tile:
                Strings(writer, "rows", tile.Rows);
                writer.WriteStartObject("colors");
                foreach (KeyValuePair<char, PartValue<RgbaColor>> colour in tile.Colours)
                {
                    writer.WritePropertyName(colour.Key.ToString());
                    Single(writer, colour.Value);
                }

                writer.WriteEndObject();
                if (tile.Scale) writer.WriteBoolean("scale", true);
                break;
            case RecordedPattern.Hatch hatch:
                writer.WriteStartObject("hatch");
                writer.WriteNumber("period", hatch.Period);
                writer.WriteNumber("width", hatch.Width);
                if (hatch.Angle != DefaultHatchAngle) writer.WriteNumber("angle", hatch.Angle);
                Optional(writer, "fore", hatch.Fore);
                Optional(writer, "back", hatch.Back);
                writer.WriteEndObject();
                break;
            case RecordedPattern.Stipple stipple:
                writer.WriteStartObject("stipple");
                writer.WriteNumber("period", stipple.Period);
                Optional(writer, "fore", stipple.Fore);
                Optional(writer, "back", stipple.Back);
                writer.WriteEndObject();
                break;
        }

        writer.WriteEndObject();
    }

    private static void FrameValue(Utf8JsonWriter writer, string name, object value)
    {
        writer.WritePropertyName(name);
        switch (value)
        {
            case string[] ids:
                writer.WriteStartArray();
                foreach (string id in ids)
                    writer.WriteStringValue(id);
                writer.WriteEndArray();
                break;
            case FramePlace place:
                Place(writer, place);
                break;
            default:
                Fixed(writer, value, plain: true);
                break;
        }
    }

    private static void Place(Utf8JsonWriter writer, FramePlace place)
    {
        writer.WriteStartObject();
        string at = place.At switch
        {
            FramePlaceAt.Saved => SavedWord,
            FramePlaceAt.Pointer => PointerWord,
            FramePlaceAt.UnderPart under => UnderPrefix + under.PartId,
            FramePlaceAt.Corner corner => ScreenPrefix + (WireWords.Spell(corner.Of) ?? Convert.ToInt64(corner.Of, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)),
            _ => throw new ArgumentOutOfRangeException(nameof(place), place.At, "No such place."),
        };
        writer.WriteString("at", at);
        if (place.OffsetX != default || place.OffsetY != default)
        {
            writer.WriteStartArray("offset");
            Fixed(writer, place.OffsetX, plain: true);
            Fixed(writer, place.OffsetY, plain: true);
            writer.WriteEndArray();
        }

        writer.WriteEndObject();
    }

    // A part's block first, then its own members, styles, states, events, values in call order, state blocks, children, roles and slots.
    private static void Body(Utf8JsonWriter writer, RecordedPart part, bool isPart, int depth = 0)
    {
        if (depth > DeepestPart)
        {
            writer.WriteStringValue($"not written: parts nested deeper than {DeepestPart}");
            return;
        }

        writer.WriteStartObject();
        if (isPart)
        {
            if (part.Id is null) writer.WriteNull(part.Block);
            else writer.WriteString(part.Block, part.Id);
            foreach (string slot in part.Slots)
                writer.WriteString(SlotMember, slot);
        }

        Members(writer, part, depth);
        writer.WriteEndObject();
    }

    private static void Members(Utf8JsonWriter writer, RecordedPart part, int depth = 0)
    {
        foreach (string own in s_ownMembers)
        {
            foreach (KeyValuePair<string, object> member in part.Fixed.Where(member => member.Key == own))
                OwnMember(writer, member.Key, member.Value);
        }

        foreach (string[] names in part.Styles)
            Strings(writer, "style", names);

        if (part.States.Count > 0)
        {
            writer.WriteStartObject("states");
            foreach (KeyValuePair<string, Condition> state in part.States)
            {
                writer.WritePropertyName(state.Key);
                ConditionValue(writer, state.Value);
            }

            writer.WriteEndObject();
        }

        if (part.Events.Count > 0)
        {
            writer.WriteStartObject("events");
            foreach (KeyValuePair<DesignEvent, string> on in part.Events)
            {
                string name = on.Key switch
                {
                    DesignEvent.Named named => named.Name,
                    DesignEvent.KeyPress key => KeyPrefix + (Enum.IsDefined(key.Key) ? key.Key.ToString() : Undefined(key.Key)),
                    _ => throw new ArgumentOutOfRangeException(nameof(part), on.Key, "No such event."),
                };
                writer.WriteString(name, on.Value);
            }

            writer.WriteEndObject();
        }

        foreach (KeyValuePair<string, object> value in part.Values)
        {
            writer.WritePropertyName(value.Key);
            Value(writer, value.Value);
        }

        if (part.Blocks.Count > 0)
        {
            writer.WriteStartArray("when");
            foreach (KeyValuePair<RecordedTest, RecordedPart> block in part.Blocks)
                When(writer, block.Key, block.Value, depth);
            writer.WriteEndArray();
        }

        List<RecordedPart> children = [.. part.Children, .. part.Roles.Where(role => role.Key == "children").Select(role => role.Value)];
        if (children.Count > 0)
        {
            writer.WriteStartArray("children");
            foreach (RecordedPart child in children)
                Body(writer, child, isPart: true, depth + 1);
            writer.WriteEndArray();
        }

        foreach (string role in s_roles)
        {
            foreach (KeyValuePair<string, RecordedPart> held in part.Roles.Where(held => held.Key == role))
            {
                writer.WritePropertyName(role);
                Body(writer, held.Value, isPart: true, depth + 1);
            }
        }

        if (part.SlotParts.Count > 0)
        {
            writer.WriteStartObject("slots");
            foreach (KeyValuePair<string, RecordedPart> slot in part.SlotParts)
            {
                writer.WritePropertyName(slot.Key);
                Body(writer, slot.Value, isPart: true, depth + 1);
            }

            writer.WriteEndObject();
        }
    }

    private static void OwnMember(Utf8JsonWriter writer, string name, object value)
    {
        switch (value)
        {
            case RecordedOverflow overflow:
                writer.WriteStartObject(name);
                writer.WriteString("button", overflow.Button);
                writer.WriteString("popup", overflow.PopupStyle);
                writer.WriteEndObject();
                break;
            case string text:
                writer.WriteString(name, text);
                break;
            case PaneReference pane:
                writer.WriteString(name, pane.ToString());
                break;
            default:
                writer.WritePropertyName(name);
                Fixed(writer, value, plain: true);
                break;
        }
    }

    private static void When(Utf8JsonWriter writer, RecordedTest test, RecordedPart block, int depth)
    {
        writer.WriteStartObject();
        if (test.BuiltIn is DesignState state) writer.WriteString("state", state.Name);
        else writer.WriteString("authorState", test.AuthorState);
        if (test.Ancestor is string ancestor) writer.WriteString("ancestorId", ancestor);
        Members(writer, block, depth + 1);
        writer.WriteEndObject();
    }

    private static void Value(Utf8JsonWriter writer, object value)
    {
        switch (value)
        {
            case RecordedList list:
                writer.WriteStartArray();
                foreach (object item in list.Items)
                    Value(writer, item);
                writer.WriteEndArray();
                break;
            case RecordedGap { IsOne: true } gap:
                Single(writer, gap.Rows);
                break;
            case RecordedGap gap:
                writer.WriteStartArray();
                Single(writer, gap.Rows);
                Single(writer, gap.Columns);
                writer.WriteEndArray();
                break;
            case RecordedAnchor anchor:
                writer.WriteStartObject();
                writer.WriteString("to", anchor.To);
                writer.WritePropertyName("edge");
                Single(writer, anchor.Edge);
                Unless(writer, "offset", anchor.Offset, default(Length));
                writer.WriteEndObject();
                break;
            case RecordedHitInset hit:
                writer.WriteStartObject();
                writer.WritePropertyName("inset");
                Single(writer, hit.Inset);
                writer.WriteEndObject();
                break;
            case RecordedTooltipText tooltip:
                Single(writer, tooltip.Text);
                break;
            case RecordedTooltipPane tooltip:
                writer.WriteStartObject();
                writer.WritePropertyName("pane");
                Fixed(writer, tooltip.Pane, plain: false);
                writer.WriteEndObject();
                break;
            case RecordedTagItemColumn column:
                writer.WriteStartObject();
                writer.WritePropertyName("column");
                Single(writer, column.Column);
                writer.WriteEndObject();
                break;
            case RecordedTagItemBlock block:
                TagItemValue(writer, block.Item);
                break;
            case RecordedPoints points:
                writer.WriteStartArray();
                foreach (PartValue<double> number in points.Numbers)
                    Single(writer, number);
                writer.WriteEndArray();
                break;
            case RecordedApplies applies:
                ConditionValue(writer, applies.Holds);
                break;
            case RecordedScrollBar bar:
                Bar(writer, bar);
                break;
            case WrittenPaint paint:
                Paint(writer, paint);
                break;
            case WrittenBorder border:
                Border(writer, border);
                break;
            case WrittenBevel bevel:
                Bevel(writer, bevel);
                break;
            case WrittenShadow shadow:
                Shadow(writer, shadow);
                break;
            case WrittenSpan span:
                Span(writer, span);
                break;
            default:
                AnySingle(writer, value);
                break;
        }
    }

    private static void Paint(Utf8JsonWriter writer, WrittenPaint paint)
    {
        switch (paint)
        {
            case WrittenPaint.Colour colour:
                Single(writer, colour.Value);
                return;
            case WrittenPaint.Pattern pattern:
                writer.WriteStartObject();
                writer.WritePropertyName("pattern");
                Single(writer, pattern.Name);
                writer.WriteEndObject();
                return;
            case WrittenPaint.Gradient gradient:
                writer.WriteStartObject();
                writer.WriteStartObject("gradient");
                Unless(writer, "kind", gradient.Kind, GradientKind.Linear);
                Unless(writer, "angle", gradient.Angle, 0.0);
                writer.WriteStartArray("stops");
                foreach (WrittenGradientStop stop in gradient.Stops)
                {
                    writer.WriteStartArray();
                    Single(writer, stop.At);
                    Single(writer, stop.Colour);
                    writer.WriteEndArray();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
                writer.WriteEndObject();
                return;
            case WrittenPaint.Image image:
                writer.WriteStartObject();
                writer.WritePropertyName("image");
                Single(writer, image.AssetPath);
                writer.WritePropertyName("fit");
                Single(writer, image.Fit);
                writer.WritePropertyName("sampling");
                Single(writer, image.Sampling);
                writer.WriteEndObject();
                return;
        }
    }

    private static void Border(Utf8JsonWriter writer, WrittenBorder border)
    {
        writer.WriteStartObject();
        Unless(writer, "width", border.Width, default(Edges));
        Optional(writer, "color", border.Colour);
        Unless(writer, "style", border.Line, BorderLine.Solid);
        if (!IsFixed(border.DashOn, default(Length)) || !IsFixed(border.DashOff, default(Length)))
        {
            writer.WriteStartArray("dash");
            Single(writer, border.DashOn);
            Single(writer, border.DashOff);
            writer.WriteEndArray();
        }

        Unless(writer, "inset", border.Inset, default(Length));
        Unless(writer, "join", border.Join, BorderJoin.SidesRunFull);
        writer.WriteEndObject();
    }

    private static void Bevel(Utf8JsonWriter writer, WrittenBevel bevel)
    {
        writer.WriteStartObject();
        Unless(writer, "style", bevel.Style, BevelStyle.Raised);
        Optional(writer, "light", bevel.Light);
        Optional(writer, "dark", bevel.Dark);
        Unless(writer, "lightWidth", bevel.LightWidth, default(Length));
        Unless(writer, "darkWidth", bevel.DarkWidth, default(Length));
        Unless(writer, "join", bevel.Join, BevelJoin.LightLast);
        writer.WriteEndObject();
    }

    private static void Shadow(Utf8JsonWriter writer, WrittenShadow shadow)
    {
        writer.WriteStartObject();
        Unless(writer, "x", shadow.X, default(Length));
        Unless(writer, "y", shadow.Y, default(Length));
        Unless(writer, "blur", shadow.Blur, default(Length));
        Unless(writer, "spread", shadow.Spread, default(Length));
        Optional(writer, "color", shadow.Colour);
        Unless(writer, "inset", shadow.Inset, false);
        writer.WriteEndObject();
    }

    private static void Span(Utf8JsonWriter writer, WrittenSpan span)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("content");
        Single(writer, span.Content);
        Unless(writer, "opacity", span.Opacity, 1.0);
        Optional(writer, "color", span.Colour);
        Optional(writer, "font", span.Face);
        Optional(writer, "size", span.Size);
        Optional(writer, "weight", span.Weight);
        Optional(writer, "case", span.Case);
        writer.WriteEndObject();
    }

    private static void Bar(Utf8JsonWriter writer, RecordedScrollBar bar)
    {
        writer.WriteStartObject();
        Optional(writer, "width", bar.Width);
        Optional(writer, "outside", bar.Outside);
        Optional(writer, "autoHide", bar.AutoHide);
        BarPart(writer, "track", bar.Track, null);
        BarPart(writer, "thumb", bar.Thumb ?? (bar.ThumbMinLength is null ? null : new RecordedPart("style", null)), bar.ThumbMinLength);
        bool glyph = bar.ArrowGlyphColor is not null || bar.ArrowGlyphWidth is not null || bar.ArrowGlyphLength is not null
            || bar.ArrowGlyphIdleColor is not null;
        if (BarPartOpened(writer, "arrows", bar.Arrows ?? (glyph ? new RecordedPart("style", null) : null)))
        {
            Optional(writer, "glyphColor", bar.ArrowGlyphColor);
            Optional(writer, "glyphIdleColor", bar.ArrowGlyphIdleColor);
            Optional(writer, "glyphWidth", bar.ArrowGlyphWidth);
            Optional(writer, "glyphLength", bar.ArrowGlyphLength);
            writer.WriteEndObject();
        }

        Optional(writer, "arrowLength", bar.ArrowLength);
        Optional(writer, "showsIdle", bar.ShowsIdle);
        writer.WriteEndObject();
    }

    private static void BarPart(Utf8JsonWriter writer, string name, RecordedPart? part, PartValue<Length>? minLength)
    {
        if (!BarPartOpened(writer, name, part)) return;

        Optional(writer, "minLength", minLength);
        writer.WriteEndObject();
    }

    // Leaves the part's object open for the values only its place takes.
    private static bool BarPartOpened(Utf8JsonWriter writer, string name, RecordedPart? part)
    {
        if (part is null) return false;

        writer.WriteStartObject(name);
        if (part.Id is not null) writer.WriteString(BarPartNameMember, part.Id);
        Members(writer, part);
        return true;
    }

    // The tag item as a labels file writes one, its fields by the names the file gives them.
    private static void TagItemValue(Utf8JsonWriter writer, TagItem item)
    {
        writer.WriteStartObject();
        writer.WriteString("itemName", item.ItemName);
        Field(writer, "value", item.Value);
        Field(writer, "placeholder", item.Placeholder);
        Field(writer, "prefix", item.Prefix);
        Field(writer, "suffix", item.Suffix);
        Field(writer, "truncate", item.Truncate);
        if (item.Format is TagItemFormat format)
        {
            writer.WritePropertyName("format");
            Format(writer, format);
        }

        if (item.Mapping is IReadOnlyDictionary<string, string> mapping)
        {
            writer.WriteStartObject("mapping");
            foreach (KeyValuePair<string, string> entry in mapping)
                writer.WriteString(entry.Key, entry.Value);
            writer.WriteEndObject();
        }

        Field(writer, "padWithZeroLeft", item.PadWithZeroLeft);
        Field(writer, "padWithZeroRight", item.PadWithZeroRight);
        Field(writer, "fontSize", item.FontSize);
        Field(writer, "fontWeight", item.FontWeight);
        Field(writer, "textWeight", item.TextWeight);
        Field(writer, "textSharpness", item.TextSharpness);
        Text(writer, "toggleGroup", item.ToggleGroup);
        Field(writer, "fontFamily", item.FontFamily);
        Text(writer, "textAlign", item.TextAlign);
        Field(writer, "lineHeight", item.LineHeight);
        Field(writer, "color", item.Color);
        Field(writer, "backgroundColor", item.BackgroundColor);
        Field(writer, "blinkColor", item.BlinkColor);
        Field(writer, "backgroundBlinkColor", item.BackgroundBlinkColor);
        if (item.ApplyWhen is Condition applyWhen)
        {
            writer.WritePropertyName("applyWhen");
            ConditionValue(writer, applyWhen);
        }

        if (item.Padding is Edges padding)
        {
            writer.WritePropertyName("padding");
            TagItemPadding(writer, padding);
        }

        if (!item.SeparatorBefore) writer.WriteBoolean("separatorBefore", false);
        Field(writer, "showPlusMinus", item.ShowPlusMinus);
        Text(writer, "leftClick", item.LeftClick);
        Text(writer, "rightClick", item.RightClick);
        Text(writer, "doubleClick", item.DoubleClick);
        Text(writer, "middleClick", item.MiddleClick);
        Text(writer, "leftDrag", item.LeftDrag);
        writer.WriteEndObject();
    }

    private static void Field(Utf8JsonWriter writer, string name, TagItemValue? value)
    {
        if (value is null) return;

        writer.WritePropertyName(name);
        switch (value)
        {
            case TagItemValue.Number number:
                Fixed(writer, number.Value, plain: false);
                return;
            case TagItemValue.Numbers numbers when !numbers.Values.All(double.IsFinite):
                Refused(writer, Number(double.NaN), plain: false);
                return;
            case TagItemValue.Numbers numbers:
                writer.WriteStartArray();
                foreach (double number in numbers.Values)
                    writer.WriteNumberValue(number);
                writer.WriteEndArray();
                return;
            case TagItemValue.Text text:
                writer.WriteStringValue(text.Written);
                return;
            case TagItemValue.InTurn inTurn:
                writer.WriteStartArray();
                foreach (string? entry in inTurn.Entries)
                {
                    if (entry is null) writer.WriteNullValue();
                    else writer.WriteStringValue(entry);
                }

                writer.WriteEndArray();
                return;
        }
    }

    private static void Format(Utf8JsonWriter writer, TagItemFormat format)
    {
        switch (format)
        {
            case TagItemFormat.Altitude:
                writer.WriteStringValue(AltitudeMode);
                return;
            case TagItemFormat.FlightLevel:
                writer.WriteStringValue(FlightLevelMode);
                return;
            case TagItemFormat.Inline inline:
                writer.WriteStartObject();
                Band(writer, "belowTransition", inline.Format.BelowTransition);
                Band(writer, "aboveTransition", inline.Format.AboveTransition);
                writer.WriteEndObject();
                return;
        }
    }

    private static void Band(Utf8JsonWriter writer, string name, AltitudeFormatBand? band)
    {
        if (band is null) return;

        writer.WriteStartObject(name);
        Text(writer, "prefix", band.Prefix);
        Text(writer, "suffix", band.Suffix);
        if (band.Digits is int digits) writer.WriteNumber("digits", digits);
        writer.WriteEndObject();
    }

    // One number, [vertical, horizontal] or [top, right, bottom, left], as the client's tag item reads its padding.
    private static void TagItemPadding(Utf8JsonWriter writer, Edges padding)
    {
        if (padding.Top == padding.Bottom && padding.Right == padding.Left && padding.Top != padding.Right
            && double.IsFinite(padding.Top) && double.IsFinite(padding.Right))
        {
            writer.WriteStartArray();
            writer.WriteNumberValue(padding.Top);
            writer.WriteNumberValue(padding.Right);
            writer.WriteEndArray();
            return;
        }

        Numbers(writer, plain: false, padding.Top, padding.Right, padding.Bottom, padding.Left);
    }

    // Written as given, compacted. Text that is not JSON goes as a JSON string, which the client reads as a file's string
    // condition is read: a reference to a key or a named rule.
    private static void ConditionValue(Utf8JsonWriter writer, Condition condition)
    {
        if (condition.Json is not string json)
        {
            writer.WriteNullValue();
            return;
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            document.RootElement.WriteTo(writer);
        }
        catch (JsonException)
        {
            writer.WriteStringValue(json);
        }
    }

    private static void Text(Utf8JsonWriter writer, string name, string? text)
    {
        if (text is not null) writer.WriteString(name, text);
    }

    private static void Strings(Utf8JsonWriter writer, string name, IEnumerable<string> texts)
    {
        writer.WriteStartArray(name);
        foreach (string text in texts)
            writer.WriteStringValue(text);
        writer.WriteEndArray();
    }

    private static void Optional<T>(Utf8JsonWriter writer, string name, PartValue<T>? value)
        where T : notnull
    {
        if (value is null) return;

        writer.WritePropertyName(name);
        Single(writer, value);
    }

    private static void Unless<T>(Utf8JsonWriter writer, string name, PartValue<T> value, T byDefault)
        where T : notnull
    {
        if (IsFixed(value, byDefault)) return;

        writer.WritePropertyName(name);
        Single(writer, value);
    }

    private static bool IsFixed<T>(PartValue<T> value, T held)
        where T : notnull
        => value is PartValue<T>.Fixed given && EqualityComparer<T>.Default.Equals(given.Value, held);

    // One arm per type a value may hold: the set is closed by the vocabulary's rows.
    private static void AnySingle(Utf8JsonWriter writer, object value)
    {
        switch (value)
        {
            case PartValue<bool> v: Single(writer, v); break;
            case PartValue<int> v: Single(writer, v); break;
            case PartValue<double> v: Single(writer, v); break;
            case PartValue<string> v: Single(writer, v); break;
            case PartValue<Length> v: Single(writer, v); break;
            case PartValue<PartSize> v: Single(writer, v); break;
            case PartValue<Edges> v: Single(writer, v); break;
            case PartValue<Corners> v: Single(writer, v); break;
            case PartValue<RgbaColor> v: Single(writer, v); break;
            case PartValue<TextBaseline> v: Single(writer, v); break;
            case PartValue<TextLineHeight> v: Single(writer, v); break;
            case PartValue<TextSpacing> v: Single(writer, v); break;
            case PartValue<ImageSource> v: Single(writer, v); break;
            case PartValue<PartHit> v: Single(writer, v); break;
            case PartValue<AnchorEdge> v: Single(writer, v); break;
            case PartValue<BevelJoin> v: Single(writer, v); break;
            case PartValue<BevelStyle> v: Single(writer, v); break;
            case PartValue<BorderJoin> v: Single(writer, v); break;
            case PartValue<BorderLine> v: Single(writer, v); break;
            case PartValue<DockSide> v: Single(writer, v); break;
            case PartValue<EdgeSmoothing> v: Single(writer, v); break;
            case PartValue<GradientKind> v: Single(writer, v); break;
            case PartValue<ImageFit> v: Single(writer, v); break;
            case PartValue<ImageSampling> v: Single(writer, v); break;
            case PartValue<InputCommit> v: Single(writer, v); break;
            case PartValue<PaintImageFit> v: Single(writer, v); break;
            case PartValue<PartAlign> v: Single(writer, v); break;
            case PartValue<PartCursor> v: Single(writer, v); break;
            case PartValue<RepeatDirection> v: Single(writer, v); break;
            case PartValue<ScrollAxis> v: Single(writer, v); break;
            case PartValue<ShapeFigure> v: Single(writer, v); break;
            case PartValue<StrokeCap> v: Single(writer, v); break;
            case PartValue<StrokeJoin> v: Single(writer, v); break;
            case PartValue<TextAlign> v: Single(writer, v); break;
            case PartValue<TextAlignBy> v: Single(writer, v); break;
            case PartValue<TextCase> v: Single(writer, v); break;
            case PartValue<TextSmoothing> v: Single(writer, v); break;
            case PartValue<TextSnap> v: Single(writer, v); break;
            case PartValue<TextTrim> v: Single(writer, v); break;
            case PartValue<TextWeight> v: Single(writer, v); break;
            case PartValue<TextWrap> v: Single(writer, v); break;
            default: throw new ArgumentOutOfRangeException(nameof(value), value, "Not a value a design writes.");
        }
    }

    // A written value is a string, entries tried in turn a list of strings, a fixed one as its type writes it.
    private static void Single<T>(Utf8JsonWriter writer, PartValue<T> value)
        where T : notnull
    {
        switch (value)
        {
            case PartValue<T>.Dynamic { IsList: false, Entries: [string only] }:
                writer.WriteStringValue(only);
                return;
            case PartValue<T>.Dynamic dynamic:
                writer.WriteStartArray();
                foreach (string entry in dynamic.Entries)
                    writer.WriteStringValue(entry);
                writer.WriteEndArray();
                return;
            case PartValue<T>.Fixed given:
                Fixed(writer, given.Value, plain: false);
                return;
        }
    }

    /// <param name="plain">True where a value is always fixed, so its text needs no marking: the frame and a part's own members.</param>
    private static void Fixed(Utf8JsonWriter writer, object value, bool plain)
    {
        switch (value)
        {
            case bool on:
                writer.WriteBooleanValue(on);
                return;
            case int whole:
                writer.WriteNumberValue(whole);
                return;
            case double number when !double.IsFinite(number):
                Refused(writer, Number(number), plain);
                return;
            case double number:
                writer.WriteNumberValue(number);
                return;
            case Length length when !double.IsFinite(length.Value):
                Refused(writer, Number(length.Value), plain);
                return;
            case Length length when length.Unit == LengthUnit.Dip:
                writer.WriteNumberValue(length.Value);
                return;
            case Length { Unit: LengthUnit.DevicePixel } length:
                Marked(writer, Number(length.Value) + DevicePixelSuffix, plain);
                return;
            case Length { Unit: LengthUnit.ZeroAdvance } length:
                Marked(writer, Number(length.Value) + ZeroAdvanceSuffix, plain);
                return;
            case Length length:
                Refused(writer, Number(length.Value) + " " + Undefined(length.Unit), plain);
                return;
            case PartSize.Exact exact:
                Fixed(writer, exact.Length, plain);
                return;
            case PartSize.Fit:
                Marked(writer, FitWord, plain);
                return;
            case PartSize.Fill fill:
                Marked(writer, fill.Weight == 1 ? FillWord : WeightedFillPrefix + fill.Weight.ToString(CultureInfo.InvariantCulture), plain);
                return;
            case Edges edges:
                Numbers(writer, plain, edges.Top, edges.Right, edges.Bottom, edges.Left);
                return;
            case Corners corners:
                Numbers(writer, plain, corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft);
                return;
            case RgbaColor colour when !IsFinite(colour):
                Refused(writer, Number(double.NaN), plain);
                return;
            case RgbaColor colour:
                Marked(writer, Hex(colour), plain);
                return;
            case TextBaseline.Auto:
                Marked(writer, AutoWord, plain);
                return;
            case TextBaseline.FromTop down:
                Fixed(writer, down.Length, plain);
                return;
            case TextLineHeight.Natural:
                Marked(writer, NaturalWord, plain);
                return;
            case TextLineHeight.Exact height:
                Fixed(writer, height.Length, plain);
                return;
            case TextSpacing.Grid:
                Marked(writer, GridWord, plain);
                return;
            case TextSpacing.Extra extra:
                Fixed(writer, extra.Dip, plain);
                return;
            case ImageSource.Asset asset:
                Marked(writer, asset.Path, plain);
                return;
            case ImageSource.Icon icon:
                Marked(writer, IconPrefix + icon.Name, plain);
                return;
            case PartHit.Box:
                Marked(writer, BoxWord, plain);
                return;
            case PartHit.None:
                Marked(writer, NoneWord, plain);
                return;
            case PartHit.Inset inset:
                writer.WriteStartObject();
                writer.WritePropertyName("inset");
                Fixed(writer, inset.Edges, plain);
                writer.WriteEndObject();
                return;
            case PaneReference pane:
                Marked(writer, pane.ToString(), plain);
                return;
            case string text:
                Marked(writer, text, plain);
                return;
            case Enum word when WireWords.Spell(word) is string spelt:
                Marked(writer, spelt, plain);
                return;
            case Enum word:
                Refused(writer, Undefined(word), plain);
                return;
            default:
                throw new ArgumentOutOfRangeException(nameof(value), value, "Not a value a design writes.");
        }
    }

    private static void Marked(Utf8JsonWriter writer, string text, bool plain)
    {
        if (plain)
        {
            writer.WriteStringValue(text);
            return;
        }

        writer.WriteStartObject();
        writer.WriteString(FixedMember, text);
        writer.WriteEndObject();
    }

    // A value the client cannot read, written so that it refuses that value alone and tells it.
    private static void Refused(Utf8JsonWriter writer, string text, bool plain) => Marked(writer, text, plain);

    // A word that is no member of its set, named so that no set reads it.
    private static string Undefined(Enum word) => $"{word.GetType().Name} {Convert.ToInt64(word, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)}";

    private static bool IsFinite(RgbaColor colour)
        => float.IsFinite(colour.R) && float.IsFinite(colour.G) && float.IsFinite(colour.B) && float.IsFinite(colour.A);

    // One number where all four are equal, else all four; each that is not finite is its own marker, which the client refuses.
    private static void Numbers(Utf8JsonWriter writer, bool plain, double first, double second, double third, double fourth)
    {
        if (first.Equals(second) && second.Equals(third) && third.Equals(fourth))
        {
            OneNumber(writer, plain, first);
            return;
        }

        writer.WriteStartArray();
        OneNumber(writer, plain, first);
        OneNumber(writer, plain, second);
        OneNumber(writer, plain, third);
        OneNumber(writer, plain, fourth);
        writer.WriteEndArray();
    }

    private static void OneNumber(Utf8JsonWriter writer, bool plain, double number)
    {
        if (double.IsFinite(number)) writer.WriteNumberValue(number);
        else Refused(writer, Number(number), plain);
    }

    private static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Hex(RgbaColor colour)
    {
        byte alpha = ByteOf(colour.A);
        string rgb = $"{ByteOf(colour.R):X2}{ByteOf(colour.G):X2}{ByteOf(colour.B):X2}";
        return alpha == byte.MaxValue ? "#" + rgb : $"#{alpha:X2}{rgb}";
    }

    private static byte ByteOf(float channel) => (byte)Math.Clamp(Math.Round(channel * 255.0), 0.0, 255.0);
}
