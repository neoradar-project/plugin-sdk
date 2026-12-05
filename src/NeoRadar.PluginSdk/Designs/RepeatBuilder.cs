using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds a repeat: a part drawn for each row of a source of the pane's contract.
/// </summary>
public sealed class RepeatBuilder : PartBuilder<RepeatBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public RepeatBuilder(string? id = null)
        : base("repeat", id, isStateBlock: false)
    {
    }

    private RepeatBuilder()
        : base("repeat", null, isStateBlock: true)
    {
    }

    /// <summary>
    /// Sets the named source of the pane's contract the repeat draws a part for each row of.
    /// </summary>
    public RepeatBuilder Source(string source)
    {
        Recorded.Fixed.Add(new("source", source));
        return this;
    }

    /// <summary>
    /// Sets the part drawn for each row.
    /// </summary>
    public RepeatBuilder Template(PartBuilder template) => Hold("template", template);

    /// <summary>
    /// Sets the part drawn before the rows.
    /// </summary>
    public RepeatBuilder Header(PartBuilder header) => Hold("header", header);

    /// <summary>
    /// Sets the part drawn before each group's rows, not drawn with no <c>groupBy</c>.
    /// </summary>
    public RepeatBuilder Group(PartBuilder group) => Hold("group", group);

    /// <summary>
    /// Sets the part drawn after the rows.
    /// </summary>
    public RepeatBuilder Footer(PartBuilder footer) => Hold("footer", footer);

    /// <summary>
    /// Sets the part drawn in place of the groups and rows while there are none.
    /// </summary>
    public RepeatBuilder Empty(PartBuilder empty) => Hold("empty", empty);

    /// <summary>
    /// Sets the gap between rows.
    /// </summary>
    public RepeatBuilder Gap(Length gap) => Gap((PartValue<Length>)gap);

    /// <summary>
    /// Sets the gap between rows.
    /// </summary>
    public RepeatBuilder Gap(PartValue<Length> gap) => Record("gap", new RecordedGap(gap, gap));

    /// <summary>
    /// Sets the gap between rows as a design writes it.
    /// </summary>
    public RepeatBuilder Gap(string authored) => Gap(PartValue<Length>.Of(authored));


    private protected override RepeatBuilder NewStateBlock() => new();

    /// <summary>
    /// Sets the <c>direction</c> property.
    /// </summary>
    public RepeatBuilder Direction(RepeatDirection value) => Set(DesignVocabulary.Repeat.Direction, new PartValue<RepeatDirection>.Fixed(value));

    /// <summary>
    /// Sets the <c>direction</c> property.
    /// </summary>
    public RepeatBuilder Direction(PartValue<RepeatDirection> value) => Set(DesignVocabulary.Repeat.Direction, value);

    /// <summary>
    /// Sets the <c>direction</c> property as a design writes it.
    /// </summary>
    public RepeatBuilder Direction(string authored) => Set(DesignVocabulary.Repeat.Direction, PartValue<RepeatDirection>.Of(authored));

    /// <summary>
    /// Sets the <c>groupBy</c> property as a design writes it.
    /// </summary>
    public RepeatBuilder GroupBy(string authored) => Set(DesignVocabulary.Repeat.GroupBy, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>groupBy</c> property.
    /// </summary>
    public RepeatBuilder GroupBy(PartValue<string> value) => Set(DesignVocabulary.Repeat.GroupBy, value);
}
