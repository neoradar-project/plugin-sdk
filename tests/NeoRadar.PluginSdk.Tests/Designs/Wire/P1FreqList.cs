using System.Collections.Generic;
using NeoRadar.PluginSdk.Designs;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

// The client's 4-Flight Freq list example, built call for call on the SDK's builders.
internal static class P1FreqList
{
    private static readonly string[] s_hatch = ["BBDD", "BDDB", "DDBB", "DBBD"];

    private static readonly string[] s_cross = ["GG....GG", ".GG..GG.", "..GGGG..", "...GG...", "..GGGG..", ".GG..GG.", "GG....GG"];

    public static IReadOnlyList<PaneBuilder> Panes()
        =>
        [
            ListPane(new PaneReference("list")).Root(ListWindow(titleStrip: TitleStrip(), headers: Headers(), row: TableRow())),
            ListPane(new PaneReference("list", "Sector")).Root(ListWindow(titleStrip: SectorTitleStrip(), headers: null, row: StripRow())),
        ];

    private static PaneBuilder Share(PaneBuilder pane)
        => pane
            .Token("frame", "#000000")
            .Token("hatchDark", "#21282C")
            .Token("listBody", "#2B3336")
            .Token("titleInk", "#B9B9B9")
            .Token("headerInk", "#AAAAAA")
            .Token("headerSortedInk", "#DCDCDC")
            .Token("boxInk", "#828282")
            .Token("rowInk", "#DCDCDC")
            .Token("rowHover", "#3A4448")
            .Token("listFace", "EuroScope")
            .Pattern("hatch", s_hatch, Colours(('B', "frame"), ('D', "hatchDark")))
            .Pattern("cross", s_cross, Colours(('G', "boxInk")))
            .Styles(ListText(), TitleText());

    private static BoxBuilder StripRow()
        => new BoxBuilder("strip")
            .Layout(BoxLayout.Row)
            .Height(20)
            .Gap(8)
            .Padding(new Edges(0, 6, 0, 6))
            .Border(WrittenBorder.Of(width: new Edges(0, 0, 1, 0), colour: Colour("frame")))
            .Event(DesignVocabulary.Events.LeftClick, "pane:selectRow")
            .Children(
                new TextBuilder("stripCallsign").Style("listText").Size(13).Weight(TextWeight.Bold).Color("headerSortedInk")
                    .Baseline(new TextBaseline.FromTop(14)).TagItem("callsign"),
                new TextBuilder("stripLevel").Style("listText").Color("rowInk").Baseline(new TextBaseline.FromTop(14)).TagItem("level"));

    private static PaneBuilder ListPane(PaneReference reference)
        => Share(new PaneBuilder(reference)).Kind(FrameKind.Float).Layer(FrameLayer.Tool)
            .Width(new PartSize.Fit()).Height(new PartSize.Fit()).Drag("titleStrip");

    private static StyleBuilder ListText()
        => new StyleBuilder("listText").Font("listFace").Size(11).Spacing(new TextSpacing.Grid()).Smoothing(TextSmoothing.Subpixel).Snap(TextSnap.Pixel);

    private static StyleBuilder TitleText()
        => new StyleBuilder("titleText").Font("listFace").Size(12).Spacing(new TextSpacing.Grid()).Smoothing(TextSmoothing.Subpixel).Color("titleInk");

    private static BoxBuilder ListWindow(BoxBuilder titleStrip, RepeatBuilder? headers, PartBuilder row)
        => new BoxBuilder("window")
            .Layout(BoxLayout.Column)
            .Width(202)
            .Border(WrittenBorder.Of(width: All(1), colour: Colour("frame")))
            .Padding(1)
            .Children(titleStrip, headers, Rows(row));

    private static BoxBuilder TitleStrip()
        => new BoxBuilder("titleStrip")
            .Layout(BoxLayout.Free)
            .Height(15)
            .Fill(new WrittenPaint.Pattern("hatch"))
            .Children(Title().Baseline(new TextBaseline.FromTop(12)), Close());

    private static BoxBuilder SectorTitleStrip()
        => new BoxBuilder("titleStrip")
            .Layout(BoxLayout.Free)
            .Height(18)
            .Fill("listBody")
            .Children(Title().Baseline(new TextBaseline.FromTop(13)).Color("headerSortedInk"));

    private static TextBuilder Title()
        => new TextBuilder("title")
            .Style("titleText")
            .X(3)
            .Y(0)
            .Height(15)
            .Spans(
                Span("&listName"),
                Span(" : "),
                Span("&listRowCount"),
                Span(" : "),
                Span("&listSortMark"),
                Span("&listSortColumn", textCase: TextCase.Upper));

    private static BoxBuilder Close()
        => new BoxBuilder("close")
            .Right(1)
            .Y(0)
            .Width(14)
            .Height(14)
            .Layout(BoxLayout.Free)
            .Border(WrittenBorder.Of(width: All(1), colour: Colour("boxInk")))
            .Name("Close list")
            .Event(DesignVocabulary.Events.LeftClick, "pane:close")
            .When(DesignVocabulary.States.Hover, hover => hover.Border(WrittenBorder.Of(width: All(1), colour: Colour("titleInk"))))
            .When(DesignVocabulary.States.Pressed, pressed => pressed.Fill("hatchDark"))
            .Children(new BoxBuilder("closeGlyph").X(3).Y(4).Width(8).Height(7).Fill(new WrittenPaint.Pattern("cross")));

    private static RepeatBuilder Headers()
        => new RepeatBuilder("headers")
            .Source("columns")
            .Direction(RepeatDirection.Row)
            .Height(18)
            .Fill("listBody")
            .Padding(new Edges(0, 0, 0, 10))
            .Template(
                new TextBuilder("header")
                    .Style("listText")
                    .Width("&columnChars")
                    .Height(18)
                    .Baseline(new TextBaseline.FromTop(11))
                    .Content("&columnTitle")
                    .Color("headerInk")
                    .State("sorted", Condition.Parse("""["==", "columnIsSorted", "1"]"""))
                    .When("sorted", sorted => sorted.Color("headerSortedInk"))
                    .Event(DesignVocabulary.Events.LeftClick, "pane:sort:&columnName")
                    .Event(DesignVocabulary.Events.DoubleClick, "pane:clearSort"));

    private static RepeatBuilder Rows(PartBuilder row)
        => new RepeatBuilder("rows")
            .Source("rows")
            .Fill("listBody")
            .Template(row)
            .Empty(new BoxBuilder("none").Height(0));

    private static BoxBuilder TableRow()
        => new BoxBuilder("row")
            .Layout(BoxLayout.Row)
            .Height(15)
            .Padding(new Edges(0, 0, 0, 10))
            .Event(DesignVocabulary.Events.LeftClick, "pane:selectRow")
            .When(DesignVocabulary.States.Hover, hover => hover.Fill("rowHover"))
            .When(DesignVocabulary.States.Selected, selected => selected.Fill("hatchDark"))
            .Children(
                new RepeatBuilder("cells")
                    .Source("columns")
                    .Direction(RepeatDirection.Row)
                    .Template(
                        new TextBuilder("cell")
                            .Style("listText")
                            .Width("&columnChars")
                            .Height(15)
                            .Baseline(new TextBaseline.FromTop(11))
                            .Color("rowInk")
                            .TagItem("&columnName")));

    private static PartValue<RgbaColor> Colour(string written) => PartValue<RgbaColor>.Of(written);

    private static Edges All(double width) => new(width, width, width, width);

    private static WrittenSpan Span(string content, TextCase? textCase = null)
        => new(PartValue<string>.Of(content), 1.0, Case: textCase is TextCase asCase ? asCase : null);

    private static IReadOnlyDictionary<char, PartValue<RgbaColor>> Colours(params (char Key, string Colour)[] colours)
    {
        Dictionary<char, PartValue<RgbaColor>> byKey = [];
        foreach ((char key, string colour) in colours)
            byKey[key] = Colour(colour);

        return byKey;
    }
}
