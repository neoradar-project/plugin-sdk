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
            .Styles(new StyleBuilder("listText").Font("Inter").Size(11).Color("FG1"))
            .Kind(FrameKind.Float)
            .Layer(FrameLayer.Tool)
            .Width(new PartSize.Fit())
            .Height(new PartSize.Fit())
            .Drag("titleStrip")
            .Root(new BoxBuilder("window")
                .Layout(BoxLayout.Column)
                .Fill("Window")
                .Border(WrittenBorder.Of(width: new Edges(1, 1, 1, 1), colour: PartValue<RgbaColor>.Of("Border0")))
                .Children(
                    new BoxBuilder("titleStrip")
                        .Layout(BoxLayout.Row)
                        .Height(18)
                        .Padding(new Edges(0, 4, 0, 4))
                        .Children(new TextBuilder("title").Style("listText").Weight(TextWeight.Bold).Content("&listName")),
                    new RepeatBuilder("headers")
                        .Source("columns")
                        .Direction(RepeatDirection.Row)
                        .Template(new TextBuilder("header").Style("listText").Color("FG2").Width("&columnWidth").Content("&columnTitle")),
                    new RepeatBuilder("rows")
                        .Direction(RepeatDirection.Column)
                        .Template(new BoxBuilder("row")
                            .Layout(BoxLayout.Row)
                            .Height(16)
                            .Event(DesignVocabulary.Events.LeftClick, "pane:selectRow")
                            .When(DesignVocabulary.States.Hover, hover => hover.Fill("rowHover"))
                            .Children(new RepeatBuilder("cells")
                                .Source("columns")
                                .Direction(RepeatDirection.Row)
                                .Template(new TextBuilder("cell").Style("listText").Width("&columnWidth").TagItem("&columnName"))))));

    /// <summary>A pane over the plugin's own contract: its heading, then a line per row of its source.</summary>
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
