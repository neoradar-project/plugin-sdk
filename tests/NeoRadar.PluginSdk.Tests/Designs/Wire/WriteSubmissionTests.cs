using System;
using System.Collections.Immutable;
using System.IO;
using System.Text;
using NeoRadar.PluginSdk.Designs;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

// The supported way a plugin's tests get the submission DesignShot's draw --wire reads: the bytes the client is handed, one line each.
public sealed class WriteSubmissionTests
{
    [Fact]
    public void WriteSubmission_WritesTheRecordedJson_AsOneLine()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("bar", "main"))
            .Root(new TextBuilder("title").Content("Line one\nline two"));
        StringWriter writer = new();

        pane.WriteSubmission(writer);

        Assert.Equal(Encoding.UTF8.GetString(pane.Record().Json.Span) + "\n", writer.ToString());
        Assert.Single(writer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void WriteSubmission_ForEachPane_WritesTheGoldenFile()
    {
        StringWriter writer = new();
        foreach (PaneBuilder pane in P1FreqList.Panes())
            pane.WriteSubmission(writer);

        Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Designs", "Wire", "p1-freq-list.json")), writer.ToString());
    }

    [Fact]
    public void WriteSubmission_LeavesTheImagesOut()
    {
        PaneBuilder pane = new PaneBuilder(new PaneReference("list"))
            .Assets(ImmutableDictionary<string, DesignAsset>.Empty.Add("assets/close.png", DesignAsset.FromBytes([0x89, 0x50, 0x4E, 0x47])));
        StringWriter writer = new();

        pane.WriteSubmission(writer);

        Assert.Equal("{\"reference\":\"list\"}\n", writer.ToString());
    }

    [Fact]
    public void WriteSubmission_NoWriter_Throws()
        => Assert.Throws<ArgumentNullException>(() => new PaneBuilder(new PaneReference("list")).WriteSubmission(null!));
}
