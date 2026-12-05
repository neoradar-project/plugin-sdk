namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a property a part or a style sets, where <typeparamref name="T"/> is what it reads as.
/// </summary>
/// <remarks>The rows are in <see cref="DesignVocabulary"/>; a plugin cannot make one.</remarks>
public sealed class ValueProperty<T>
    where T : notnull
{
    internal ValueProperty(string name) => Name = name;

    /// <summary>
    /// Gets the property's name as a design writes it.
    /// </summary>
    public string Name { get; }
}
