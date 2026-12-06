using System.Text;
using NeoRadar.PluginSdk.Designs;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

// A tag item's fields take every form a labels file gives them, written as the client's tag item reads them.
public sealed class TagItemFormsTests
{
    [Fact]
    public void TagItemPadding_IsWrittenAsTheNumbersTheClientReads_NotAsText()
    {
        Assert.Equal("{\"itemName\":\"a\",\"padding\":2}", Written(new TagItem { ItemName = "a", Padding = 2 }));
        Assert.Equal("{\"itemName\":\"a\",\"padding\":[1,2]}", Written(new TagItem { ItemName = "a", Padding = new Edges(1, 2, 1, 2) }));
        Assert.Equal("{\"itemName\":\"a\",\"padding\":[1,2,3,4]}", Written(new TagItem { ItemName = "a", Padding = new Edges(1, 2, 3, 4) }));
    }

    [Fact]
    public void TagItemValues_TakeANumber_Numbers_TextAndEntriesInTurn()
    {
        TagItem item = new()
        {
            ItemName = "a",
            Value = new TagItemValue.InTurn(["=assigned", null, "&callsign"]),
            Prefix = "[",
            FontSize = 12,
            Color = new TagItemValue.Numbers([255, 128, 0]),
        };

        Assert.Equal(
            "{\"itemName\":\"a\",\"value\":[\"=assigned\",null,\"&callsign\"],\"prefix\":\"[\",\"fontSize\":12,\"color\":[255,128,0]}",
            Written(item));
    }

    [Fact]
    public void TagItemFormat_IsAModeOrAnInlineAltitudeFormat()
    {
        Assert.Equal("{\"itemName\":\"a\",\"format\":\"flightLevel\"}", Written(new TagItem { ItemName = "a", Format = new TagItemFormat.FlightLevel() }));
        Assert.Equal(
            "{\"itemName\":\"a\",\"format\":{\"belowTransition\":{\"prefix\":\"A\",\"digits\":2},\"aboveTransition\":{\"suffix\":\"F\"}}}",
            Written(new TagItem
            {
                ItemName = "a",
                Format = new TagItemFormat.Inline(new AltitudeFormat(new AltitudeFormatBand("A", null, 2), new AltitudeFormatBand(null, "F", null))),
            }));
    }

    [Fact]
    public void TagItemNumber_NotFinite_IsWrittenAsAFormTheClientRefuses_NotThrown()
    {
        Assert.Equal("{\"itemName\":\"a\",\"fontSize\":{\"=\":\"NaN\"},\"padding\":{\"=\":\"NaN\"}}", Written(new TagItem { ItemName = "a", FontSize = double.NaN, Padding = double.NaN }));
    }

    private static string Written(TagItem item)
    {
        string json = Encoding.UTF8.GetString(new PaneBuilder(new PaneReference("list")).Root(new TextBuilder().TagItem(item)).Record().Json.Span);
        const string Before = "{\"reference\":\"list\",\"root\":{\"text\":null,\"tagItem\":";
        Assert.StartsWith(Before, json);
        return json[Before.Length..^2];
    }
}
