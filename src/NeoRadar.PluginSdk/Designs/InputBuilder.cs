using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Rendering;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Builds an input: a field of the pane's contract the controller edits, drawn by its children.
/// </summary>
public sealed class InputBuilder : PartBuilder<InputBuilder>
{
    /// <summary>
    /// Creates a builder for a part with an id, or none.
    /// </summary>
    public InputBuilder(string? id = null)
        : base("input", id, isStateBlock: false)
    {
    }

    private InputBuilder()
        : base("input", null, isStateBlock: true)
    {
    }

    /// <summary>
    /// Adds children in the order given, where a null is an empty slot and is left out.
    /// </summary>
    public InputBuilder Children(params PartBuilder?[] children)
    {
        Recorded.Children.AddRange(children.OfType<PartBuilder>().Select(child => child.Recorded));
        return this;
    }


    private protected override InputBuilder NewStateBlock() => new();

    /// <summary>
    /// Sets the <c>field</c> property.
    /// </summary>
    public InputBuilder Field(string name) => Set(DesignVocabulary.Input.Field, new PartValue<string>.Fixed(name));

    /// <summary>
    /// Sets the <c>commit</c> property.
    /// </summary>
    public InputBuilder Commit(InputCommit value) => Set(DesignVocabulary.Input.Commit, new PartValue<InputCommit>.Fixed(value));

    /// <summary>
    /// Sets the <c>commit</c> property.
    /// </summary>
    public InputBuilder Commit(PartValue<InputCommit> value) => Set(DesignVocabulary.Input.Commit, value);

    /// <summary>
    /// Sets the <c>commit</c> property as a design writes it.
    /// </summary>
    public InputBuilder Commit(string authored) => Set(DesignVocabulary.Input.Commit, PartValue<InputCommit>.Of(authored));

    /// <summary>
    /// Sets the <c>placeholder</c> property as a design writes it.
    /// </summary>
    public InputBuilder Placeholder(string authored) => Set(DesignVocabulary.Input.Placeholder, PartValue<string>.Of(authored));

    /// <summary>
    /// Sets the <c>placeholder</c> property.
    /// </summary>
    public InputBuilder Placeholder(PartValue<string> value) => Set(DesignVocabulary.Input.Placeholder, value);
}
