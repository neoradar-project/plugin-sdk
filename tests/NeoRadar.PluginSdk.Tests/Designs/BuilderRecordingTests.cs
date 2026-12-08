using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Designs;
using NeoRadar.PluginSdk.Rendering;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs;

// The builders record every call in order and check nothing, so the client's builders give every finding.
public sealed class BuilderRecordingTests
{
    // A use names a client component and gives its slots their parts, each recorded with its slot's name.
    [Fact]
    public void UseComponentAndSlot_RecordTheComponentsName_AndEachSlotsPartByItsName()
    {
        UseBuilder use = new UseBuilder("caption").Component("windowCaption").Slot("maximise", new BoxBuilder("max"));

        Assert.Equal("windowCaption", Assert.Single(use.Recorded.Fixed, member => member.Key == "component").Value);
        KeyValuePair<string, RecordedPart> slot = Assert.Single(use.Recorded.SlotParts);
        Assert.Equal(("maximise", "max"), (slot.Key, slot.Value.Id));
    }

    [Fact]
    public void TypedSetter_RecordsTheRowNameAndTheValueAsGiven()
    {
        TextBuilder text = new TextBuilder("title").Size(12).Weight("bold").Color("titleInk");

        Assert.Equal(["size", "weight", "color"], text.Recorded.Values.Select(value => value.Key));
        Assert.Equal(new PartValue<double>.Fixed(12), text.Recorded.Values[0].Value);
        Assert.IsType<PartValue<TextWeight>.Dynamic>(text.Recorded.Values[1].Value);
    }

    [Fact]
    public void Set_ARowOfAnotherBlock_IsRecordedWithThatBlock_AndItsOwnAndCommonRowsByNameAlone()
    {
        TextBuilder text = new TextBuilder("t")
            .Set(DesignVocabulary.Image.Color, PartValue<RgbaColor>.Of("accent"))
            .Set(DesignVocabulary.Text.Color, PartValue<RgbaColor>.Of("accent"))
            .Set(DesignVocabulary.Common.Width, PartValue<PartSize>.Of("fit"));
        ImageBuilder image = new ImageBuilder("i").Set(DesignVocabulary.Text.Color, PartValue<RgbaColor>.Of("accent"));
        StyleBuilder style = new StyleBuilder("s").Set(DesignVocabulary.Image.Color, PartValue<RgbaColor>.Of("accent"));

        Assert.Equal(["image.color", "color", "width"], text.Recorded.Values.Select(value => value.Key));
        Assert.Equal("text.color", Assert.Single(image.Recorded.Values).Key);
        Assert.Equal("color", Assert.Single(style.Recorded.Values).Key);
    }

    [Fact]
    public void FixedWordAndWrittenWord_StayApart()
    {
        TextBuilder text = new TextBuilder().Weight(TextWeight.Bold).Weight("bold");

        Assert.IsType<PartValue<TextWeight>.Fixed>(text.Recorded.Values[0].Value);
        Assert.IsType<PartValue<TextWeight>.Dynamic>(text.Recorded.Values[1].Value);
    }

    [Fact]
    public void When_RecordsTheStateBlockApartFromThePartsOwnValues()
    {
        BoxBuilder box = new BoxBuilder("row")
            .Fill("listBody")
            .When(DesignVocabulary.States.Hover, hover => hover.Fill("rowHover").When(DesignVocabulary.States.Pressed, pressed => pressed.Opacity(0.5)));

        Assert.Single(box.Recorded.Values);
        KeyValuePair<RecordedTest, RecordedPart> hover = Assert.Single(box.Recorded.Blocks);
        Assert.Equal(DesignVocabulary.States.Hover, hover.Key.BuiltIn);
        Assert.Single(hover.Value.Values);
        Assert.Equal(DesignVocabulary.States.Pressed, Assert.Single(hover.Value.Blocks).Key.BuiltIn);
    }

    // A structural call inside a state block is recorded so the client refuses it with its own finding.
    [Fact]
    public void StructuralCallInAStateBlock_IsRecordedForTheClientToRefuse()
    {
        BoxBuilder box = new BoxBuilder().When("sorted", sorted => sorted.Layout(BoxLayout.Row).Children(new TextBuilder()));

        RecordedPart block = Assert.Single(box.Recorded.Blocks).Value;
        Assert.Single(block.Fixed);
        Assert.Single(block.Children);
    }

    [Fact]
    public void Children_LeaveOutAnEmptySlot_AndKeepTheirOrder()
    {
        BoxBuilder box = new BoxBuilder().Children(new TextBuilder("a"), null, new ImageBuilder("b"));

        Assert.Equal(["a", "b"], box.Recorded.Children.Select(child => child.Id));
        Assert.Equal(["text", "image"], box.Recorded.Children.Select(child => child.Block));
    }

    // The client checks a slot's name as it does in process, so the part that fills it carries the name, written or not.
    [Fact]
    public void Fill_RecordsTheSlotsName_OnThePartThatFillsIt_AndTheWireCarriesIt()
    {
        BoxBuilder fallback = new("b");
        PartBuilder? given = new SlotBuilder("9bad").Fill(new TextBuilder("a"), fallback);
        PartBuilder? byDefault = new SlotBuilder().Fill(null, fallback);

        Assert.Equal(["9bad"], given!.Recorded.Slots);
        Assert.Equal(["content"], byDefault!.Recorded.Slots);
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder("root").Children(given)).Record().Json.Span);
        Assert.Contains("{\"text\":\"a\",\"slot\":\"9bad\"}", json);
    }

    // A slot nothing fills is still a call the client checks the name of, so it is written as the slot alone.
    [Fact]
    public void Fill_WithNothing_IsWrittenAsTheSlotAlone_AndHasNoId()
    {
        PartBuilder? empty = new SlotBuilder("9bad").Fill(null);

        Assert.NotNull(empty);
        Assert.Null(empty.Id);
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder("root").Children(empty, new TextBuilder("a"))).Record().Json.Span);
        Assert.Contains("\"children\":[{\"slot\":\"9bad\"},{\"text\":\"a\"}]", json);
    }

    // A gap of one value is written as one, so the client checks it once and, refused, leaves it unset rather than 0.
    [Fact]
    public void Gap_OfOneValue_IsWrittenAsOne_AndOfTwoAsAPair()
    {
        BoxBuilder root = new BoxBuilder("root").Gap(4).Children(
            new BoxBuilder("a").Gap(PartValue<Length>.Of("rowGap")),
            new BoxBuilder("b").Gap(new Length(2), new Length(6)),
            new RepeatBuilder("c").Gap(3));
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Styles(new StyleBuilder("s").Gap(5)).Root(root).Record().Json.Span);

        Assert.Contains("\"gap\":4", json);
        Assert.Contains("\"gap\":\"rowGap\"", json);
        Assert.Contains("\"gap\":[2,6]", json);
        Assert.Contains("\"gap\":3", json);
        Assert.Contains("\"gap\":5", json);
    }

    // The client names a bar part's style as in process, so the wire carries the name the plugin gave it.
    [Fact]
    public void Bar_WritesEachPartsStyleName_AndNoneForAThumbMadeForItsMinimumLength()
    {
        ScrollBuilder named = new ScrollBuilder("a").Bar(track: new StyleBuilder("rail").Style("x").Name("Track").Opacity(0.5), arrows: new StyleBuilder("9bad"));
        ScrollBuilder unnamed = new ScrollBuilder("b").Bar(thumbMinLength: new PartValue<Length>.Fixed(new Length(20)));
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder("root").Children(named, unnamed)).Record().Json.Span);

        Assert.Contains("\"bar\":{\"track\":{\"styleName\":\"rail\",\"style\":[\"x\"],\"name\":\"Track\",\"opacity\":0.5},\"arrows\":{\"styleName\":\"9bad\"}}", json);
        Assert.Contains("\"bar\":{\"thumb\":{\"minLength\":20}}", json);
    }

    // NERC's bar is 5 wide with arrows 8 long; a bar given no arrow length writes none, so the client keeps square arrows.
    [Fact]
    public void Bar_WritesAnArrowLength_OnlyWhereOneIsGiven()
    {
        ScrollBuilder nerc = new ScrollBuilder("a").Bar(width: new PartValue<Length>.Fixed(new Length(5)), arrowLength: new PartValue<Length>.Fixed(new Length(8)));
        ScrollBuilder plain = new ScrollBuilder("b").Bar(width: new PartValue<Length>.Fixed(new Length(5)));
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder("root").Children(nerc, plain)).Record().Json.Span);

        Assert.Contains("\"bar\":{\"width\":5,\"arrowLength\":8}", json);
        Assert.Contains("\"bar\":{\"width\":5}", json);
    }

    // The theme's arrow colour by name, and NERC's 4 by 2 triangle, written into the arrows part.
    [Fact]
    public void Bar_WritesAnArrowsGlyphValues_IntoItsArrowsPart_OnlyWhereGiven()
    {
        ScrollBuilder nerc = new ScrollBuilder("a").Bar(
            arrowGlyphColor: PartValue<RgbaColor>.Of("ScrollBar.Arrow"),
            arrowGlyphWidth: new PartValue<Length>.Fixed(new Length(4)),
            arrowGlyphLength: new PartValue<Length>.Fixed(new Length(2)));
        ScrollBuilder plain = new ScrollBuilder("b").Bar(width: new PartValue<Length>.Fixed(new Length(5)));
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder("root").Children(nerc, plain)).Record().Json.Span);

        Assert.Contains("\"bar\":{\"arrows\":{\"glyphColor\":\"ScrollBar.Arrow\",\"glyphWidth\":4,\"glyphLength\":2}", json);
        Assert.Contains("\"bar\":{\"width\":5}", json);
    }

    // A chat message's web address opens in the browser where the part says so.
    [Fact]
    public void Links_AndALinkColour_AreWrittenOnTheText()
    {
        TextBuilder message = new TextBuilder("message").Content("{chatMessageText}").Links(true).LinkColor("Accent");
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("chat", "main")).Root(message).Record().Json.Span);

        Assert.Contains("\"links\":true", json);
        Assert.Contains("\"linkColor\":\"Accent\"", json);
    }

    [Fact]
    public void DragsWindow_IsWrittenOnThePart()
    {
        BoxBuilder title = new BoxBuilder("title").DragsWindow(true).Event(DesignVocabulary.Events.LeftClick, "menu:other");
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("bar", "main")).Root(title).Record().Json.Span);

        Assert.Contains("\"dragsWindow\":true", json);
    }

    // NERC's bays: drawn while idle, grey arrows then and yellow while they scroll.
    [Fact]
    public void Bar_WritesShowsIdle_AndAnIdleGlyphColour_OnlyWhereGiven()
    {
        ScrollBuilder nerc = new ScrollBuilder("a").Bar(
            arrowGlyphColor: PartValue<RgbaColor>.Of("#FFFF00"), arrowGlyphIdleColor: PartValue<RgbaColor>.Of("#808080"), showsIdle: true);
        string json = System.Text.Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder("root").Children(nerc)).Record().Json.Span);

        Assert.Contains("\"bar\":{\"arrows\":{\"glyphColor\":\"#FFFF00\",\"glyphIdleColor\":\"#808080\"},\"showsIdle\":true}", json);
    }

    // The pane's own table holds what it names; a name it lacks is left for the client to read from the theme.
    [Fact]
    public void Token_KeepsThePanesTableInCallOrder()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list", "Sector"))
            .Token("frame", "#000000")
            .Token("gap", 4);

        Assert.Equal(["frame", "gap"], pane.Tokens.Select(token => token.Key));
        Assert.Equal(new TokenValue.Number(4), pane.Tokens[1].Value);
        Assert.Equal("list", pane.Contract);
    }

    [Theory]
    [InlineData(FrameCorner.Across, "across")]
    [InlineData(FrameCorner.Sides, "sides")]
    public void CornerOfADockedPane_IsWrittenInTheFrameAsItsWord(FrameCorner corner, string word)
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "bottom")).Kind(FrameKind.Dock).Edge(FrameEdge.Bottom).Corner(corner).Root(new BoxBuilder("b"));

        string json = System.Text.Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal($"{{\"reference\":\"bar:bottom\",\"frame\":{{\"kind\":\"dock\",\"edge\":\"bottom\",\"corner\":\"{word}\"}},\"root\":{{\"box\":\"b\"}}}}", json);
    }
}
