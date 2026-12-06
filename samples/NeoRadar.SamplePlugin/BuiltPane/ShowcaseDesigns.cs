using NeoRadar.PluginSdk.Designs;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.SamplePlugin.BuiltPane;

/// <summary>The panes the showcase builds, written as the client's own examples are.</summary>
internal static class ShowcaseDesigns
{
    /// <summary>A list with a title strip, a header of column names and a row per item; colours it names are the theme's.</summary>
    public static PaneBuilder List(PaneReference reference)
        => new PaneBuilder(reference)
            .Token("rowHover", "#2A3A44")
            .Token("rowSelected", "#24495A")
            .Token("buttonPressed", "#3A4E5A")
            .Token("accent", "#3FD0E0")
            .Styles(
                new StyleBuilder("listText").Font("Inter").Size(11).Color("FG1"),
                new StyleBuilder("titleButton")
                    .Font("Inter").Size(11).Color("FG2")
                    .Padding(new Edges(0, 4, 0, 4))
                    .Border(WrittenBorder.Of(width: new Edges(1, 1, 1, 1), colour: PartValue<RgbaColor>.Of("Border0")))
                    .When(DesignVocabulary.States.Hover, hover => hover.Color("FG1").Border(Outline("accent")))
                    .When(DesignVocabulary.States.Pressed, pressed => pressed.Fill("buttonPressed"))
                    .When(DesignVocabulary.States.Active, active => active.Color("accent").Border(Outline("accent"))))
            .Kind(FrameKind.Float)
            .Layer(FrameLayer.Tool)
            .Width(new PartSize.Fit())
            .Height(new PartSize.Fit())
            .Drag("titleStrip")
            .Root(new BoxBuilder("window")
                .Layout(BoxLayout.Column)
                .Fill("Window")
                .Border(WrittenBorder.Of(width: new Edges(1, 1, 1, 1), colour: PartValue<RgbaColor>.Of("Border0")))
                .Children(TitleStrip(), Headers(), Rows()));

    // Name, row count and sort on the left; list size, collapse, pin and close on the right.
    private static BoxBuilder TitleStrip()
        => new BoxBuilder("titleStrip")
            .Layout(BoxLayout.Row)
            .Height(18)
            .Gap(4)
            .Padding(new Edges(0, 4, 0, 4))
            .Children(
                new TextBuilder("title").Style("listText").Weight(TextWeight.Bold).Content("&listName"),
                new TextBuilder("count").Style("listText").Color("FG2").Content("&listRowCount"),
                new TextBuilder("sort").Style("listText").Color("accent").Content("&listSortMark"),
                new BoxBuilder("spacer").Width(new PartSize.Fill()),
                SizeButton("sizeAll", "All", "unlimited"),
                SizeButton("size10", "10", "max:10"),
                SizeButton("size20", "20", "max:20"),
                TitleButton("collapse", "_", "Collapse list", "pane:toggleCollapse"),
                TitleButton("pin", "P", "Pin list", "pane:togglePin"),
                TitleButton("close", "x", "Close list", "pane:close"));

    private static TextBuilder TitleButton(string id, string glyph, string name, string action)
        => new TextBuilder(id).Style("titleButton").Name(name).Content(glyph)
            .Event(DesignVocabulary.Events.LeftClick, action);

    // A size button shows as on while the list holds that size.
    private static TextBuilder SizeButton(string id, string label, string size)
        => new TextBuilder(id).Style("titleButton").Name($"List size {label}").Content(label)
            .Event(DesignVocabulary.Events.LeftClick, $"pane:setSize:{size}")
            .State("current", Condition.Parse($$"""["==", "listSize", "{{size}}"]"""))
            .When("current", current => current.Color("accent").Border(Outline("accent")));

    // A header sorts on a click, toggling A to Z and Z to A; a double click clears the sort.
    private static RepeatBuilder Headers()
        => new RepeatBuilder("headers")
            .Source("columns")
            .Direction(RepeatDirection.Row)
            .Template(new TextBuilder("header").Style("listText").Color("FG2").Width("&columnWidth").Content("&columnTitle")
                .Event(DesignVocabulary.Events.LeftClick, "pane:sort:&columnName")
                .Event(DesignVocabulary.Events.DoubleClick, "pane:clearSort")
                .State("sorted", Condition.Parse("""["==", "columnIsSorted", "1"]"""))
                .When("sorted", sorted => sorted.Color("accent").Weight(TextWeight.Bold))
                .When(DesignVocabulary.States.Hover, hover => hover.Color("FG1")));

    // The focused aircraft's row is selected wherever it was focused: the radar, another list or this one.
    private static ScrollBuilder Rows()
        => new ScrollBuilder("rowsScroll")
            .Axis(ScrollAxis.Vertical)
            .MaxHeight(new Length(320))
            .Children(new RepeatBuilder("rows")
                .Direction(RepeatDirection.Column)
                .Template(new BoxBuilder("row")
                    .Layout(BoxLayout.Row)
                    .Height(16)
                    .Event(DesignVocabulary.Events.LeftClick, "pane:selectRow")
                    .When(DesignVocabulary.States.Hover, hover => hover.Fill("rowHover"))
                    .When(DesignVocabulary.States.Selected, selected => selected
                        .Fill("rowSelected")
                        .Border(WrittenBorder.Of(width: new Edges(1, 0, 1, 0), colour: PartValue<RgbaColor>.Of("accent"))))
                    .Children(new RepeatBuilder("cells")
                        .Source("columns")
                        .Direction(RepeatDirection.Row)
                        .Template(new TextBuilder("cell").Style("listText").Width("&columnWidth").TagItem("&columnName")))));

    private static WrittenBorder Outline(string colour)
        => WrittenBorder.Of(width: new Edges(1, 1, 1, 1), colour: PartValue<RgbaColor>.Of(colour));

    public static PaneBuilder Notes(PaneReference reference)
        => new PaneBuilder(reference)
            .Kind(FrameKind.Float)
            .Layer(FrameLayer.Tool)
            .Open(FrameOpen.Start)
            .Width(new PartSize.Fit())
            .Height(new PartSize.Fit())
            .Drag("heading")
            .Root(new BoxBuilder("notes")
                .Layout(BoxLayout.Column)
                .Padding(4)
                .Gap(2)
                .Fill("Window")
                .Children(
                    new TextBuilder("heading").Weight(TextWeight.Bold).Content("&heading"),
                    new RepeatBuilder("lines")
                        .Source("lines")
                        .Template(new TextBuilder("line").Content("&text"))
                        .Empty(new TextBuilder("none").Color("FG2").Content("No notes"))));
}
