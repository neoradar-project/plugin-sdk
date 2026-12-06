using System.Text;
using NeoRadar.PluginSdk.Designs;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

// The client unsets one bad value with a finding, so the pane is written whole with that value in a form it refuses.
public sealed class RecordNeverThrowsTests
{
    [Fact]
    public void NonFiniteNumber_IsWrittenAsTextTheClientRefuses_NotThrown()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Opacity(double.PositiveInfinity)
            .Token("gap", double.NaN)
            .Root(new BoxBuilder("b").Width(40).Opacity(double.NaN).Padding(new Edges(double.NaN, double.NaN, double.NaN, double.NaN)));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal(
            "{\"reference\":\"list\",\"tokens\":{\"gap\":{\"=\":\"NaN\"}},\"frame\":{\"opacity\":\"Infinity\"},"
            + "\"root\":{\"box\":\"b\",\"width\":40,\"opacity\":{\"=\":\"NaN\"},\"padding\":{\"=\":\"NaN\"}}}",
            json);
    }

    [Fact]
    public void FourSidesOfOneInfinity_AreWrittenAsThatInfinity_NotAsNaN()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Root(new BoxBuilder("b")
                .Margin(new Edges(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity))
                .Corners(new Corners(double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity)));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal(
            "{\"reference\":\"list\",\"root\":{\"box\":\"b\",\"margin\":{\"=\":\"Infinity\"},\"corners\":{\"=\":\"-Infinity\"}}}",
            json);
    }

    [Fact]
    public void FourSidesWithSomeNotFinite_AreWrittenFourWithEachItsOwnMarker()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .ResizeBorder(new Edges(1, double.PositiveInfinity, 1, 1))
            .Root(new BoxBuilder("b")
                .Margin(new Edges(1, double.PositiveInfinity, 1, double.NaN))
                .Corners(new Corners(double.NegativeInfinity, 2, 2, 2)));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal(
            "{\"reference\":\"list\",\"frame\":{\"resizeBorder\":[1,\"Infinity\",1,1]},"
            + "\"root\":{\"box\":\"b\",\"margin\":[1,{\"=\":\"Infinity\"},1,{\"=\":\"NaN\"}],\"corners\":[{\"=\":\"-Infinity\"},2,2,2]}}",
            json);
    }

    [Fact]
    public void CornerOfTheScreenThatIsNone_IsWrittenAsItsNumber_ForTheClientToRefuse()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Place(new FramePlace(new FramePlaceAt.Corner((ScreenCorner)99)))
            .Root(new BoxBuilder("b"));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal("{\"reference\":\"list\",\"frame\":{\"place\":{\"at\":\"screen:99\"}},\"root\":{\"box\":\"b\"}}", json);
    }

    [Fact]
    public void LengthOfAUnitThatIsNone_IsWrittenWithItsValueAndTheUnitsNumber()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Root(new BoxBuilder("b").Width(new PartSize.Exact(new Length(4, (LengthUnit)99))));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal("{\"reference\":\"list\",\"root\":{\"box\":\"b\",\"width\":{\"=\":\"4 LengthUnit 99\"}}}", json);
    }

    [Fact]
    public void UndefinedWord_IsWrittenAsTextTheClientRefuses_NotThrown()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Kind((FrameKind)99)
            .Root(new TextBuilder("t").Weight((TextWeight)99).Content("x").Event(new DesignEvent.KeyPress((DesignKey)999), "pane:close"));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal(
            "{\"reference\":\"list\",\"frame\":{\"kind\":\"FrameKind 99\"},"
            + "\"root\":{\"text\":\"t\",\"events\":{\"key:DesignKey 999\":\"pane:close\"},\"weight\":{\"=\":\"TextWeight 99\"},\"content\":\"x\"}}",
            json);
    }

    // A part held inside itself is written to a depth the client refuses whole, never followed for ever.
    [Fact]
    public void PartHeldInsideItself_IsWrittenToAFiniteDepth_NotFollowedForEver()
    {
        BoxBuilder box = new("loop");
        box.Children(box);

        string json = Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(box).Record().Json.Span);

        Assert.Contains("\"not written: parts nested deeper than 64\"", json);
    }
}
