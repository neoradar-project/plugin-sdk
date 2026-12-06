using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NeoRadar.PluginSdk.Designs;
using NeoRadar.PluginSdk.Rendering;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

// The client replays this file to the panes its own builders make, so a pane built here must write it byte for byte.
public sealed class GoldenWireTests
{
    private static readonly string s_golden = Path.Combine(AppContext.BaseDirectory, "Designs", "Wire", "p1-freq-list.json");

    [Fact]
    public void P1FreqList_WritesTheGoldenFile_ByteForByte()
    {
        byte[] golden = File.ReadAllBytes(s_golden);

        List<byte> written = [];
        foreach (PaneBuilder pane in P1FreqList.Panes())
        {
            written.AddRange(pane.Record().Json.ToArray());
            written.Add((byte)'\n');
        }

        Assert.Equal(Encoding.UTF8.GetString(golden), Encoding.UTF8.GetString([.. written]));
        Assert.Equal(golden, written.ToArray());
    }

    [Fact]
    public void Record_CarriesEachAssetsBytes_UnderItsPath()
    {
        byte[] image = [0x89, 0x50, 0x4E, 0x47];
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Assets(System.Collections.Immutable.ImmutableDictionary<string, DesignAsset>.Empty.Add("assets/close.png", DesignAsset.FromBytes(image)));

        PaneRecording recorded = pane.Record();

        Assert.Equal(image, recorded.Assets["assets/close.png"].ToArray());
    }

    // The client takes a fit or sampling left out as none and nearest, so a paint's own are always written, contain and nearest included.
    [Fact]
    public void ImagePaint_AtContainAndNearest_IsNotDropped()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Root(new BoxBuilder("face").Fill(new WrittenPaint.Image("assets/face.png", PaintImageFit.Contain, ImageSampling.Nearest))
                .When(DesignVocabulary.States.Hover, hover => hover.Fill(new WrittenPaint.Image("assets/face.png", PaintImageFit.Cover, ImageSampling.Smooth))));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Contains("\"fill\":[{\"image\":\"assets/face.png\",\"fit\":{\"=\":\"contain\"},\"sampling\":{\"=\":\"nearest\"}}]", json);
        Assert.Contains("\"fill\":[{\"image\":\"assets/face.png\",\"fit\":{\"=\":\"cover\"},\"sampling\":{\"=\":\"smooth\"}}]", json);
    }

    [Fact]
    public void FixedValues_WriteTheirSpelling_AndWrittenOnesStayText()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"), "notes")
            .Width(new PartSize.Fill(2))
            .Place(new FramePlace(new FramePlaceAt.Corner(ScreenCorner.TopRight), 4, -2))
            .Root(new TextBuilder("t")
                .Size(12)
                .Color(new PartValue<RgbaColor>.Fixed(RgbaColor.FromBytes(0x12, 0x34, 0x56, 0x80)))
                .Width(new PartSize.Fit())
                .Height(new PartSize.Exact(new Length(3, LengthUnit.DevicePixel)))
                .Padding(new Edges(1, 2, 1, 2))
                .Content(PartValue<string>.OfFirst("&a", "&b"))
                .Event(new DesignEvent.KeyPress(DesignKey.VcEscape), "pane:close"));

        string json = Encoding.UTF8.GetString(pane.Record().Json.Span);

        Assert.Equal(
            "{\"reference\":\"list\",\"contract\":\"notes\",\"frame\":{\"width\":\"fill:2\",\"place\":{\"at\":\"screen:topRight\",\"offset\":[4,-2]}},"
            + "\"root\":{\"text\":\"t\",\"events\":{\"key:VcEscape\":\"pane:close\"},\"size\":12,\"color\":{\"=\":\"#80123456\"},\"width\":{\"=\":\"fit\"},"
            + "\"height\":{\"=\":\"3px\"},\"padding\":[1,2,1,2],\"content\":[\"&a\",\"&b\"]}}",
            json);
    }

    [Fact]
    public void PlaceUnderAPart_WritesUnderAndItsId()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list")).Place(new FramePlace(new FramePlaceAt.UnderPart("titleStrip")));

        Assert.Equal("{\"reference\":\"list\",\"frame\":{\"place\":{\"at\":\"under:titleStrip\"}}}", Encoding.UTF8.GetString(pane.Record().Json.Span));
    }

    [Fact]
    public void Style_CalledTwice_WritesTwoMembers()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list")).Root(new BoxBuilder().Style("a").Style("b", "c"));

        Assert.Equal(
            "{\"reference\":\"list\",\"root\":{\"box\":null,\"style\":[\"a\"],\"style\":[\"b\",\"c\"]}}",
            Encoding.UTF8.GetString(pane.Record().Json.Span));
    }
}
