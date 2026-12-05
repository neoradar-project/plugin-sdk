using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a value as a design holds it, where <typeparamref name="T"/> is what it reads as.
/// </summary>
/// <remarks>Every token is still a name here, looked up by the client when the value is read.</remarks>
public abstract record WrittenValue<T>
    where T : notnull
{
    private protected WrittenValue()
    {
    }
}

/// <summary>
/// Represents a single value: fixed, or written as a design writes it and read when it is drawn.
/// </summary>
public abstract record PartValue<T> : WrittenValue<T>
    where T : notnull
{
    private PartValue()
    {
    }

    /// <summary>
    /// Converts a value to a part value, taking a string as a design writes it and any other value as fixed.
    /// </summary>
    public static implicit operator PartValue<T>(T value) => value is string authored ? Of(authored) : new Fixed(value);

    /// <summary>
    /// Creates a value as a design writes a string: a token's name, a <c>&amp;key</c>, a <c>=rule</c> or text.
    /// </summary>
    public static PartValue<T> Of(string authored) => new Dynamic([authored ?? string.Empty], IsList: false);

    /// <summary>
    /// Creates a value from entries tried in order, the first that matches and reads winning.
    /// </summary>
    public static PartValue<T> OfFirst(params string[] entries) => new Dynamic([.. entries], IsList: true);

    /// <summary>
    /// Represents a value that never changes.
    /// </summary>
    public sealed record Fixed(T Value) : PartValue<T>;

    /// <summary>
    /// Represents a value as written, read by the client each time it is drawn.
    /// </summary>
    /// <param name="Entries">The entries as written.</param>
    /// <param name="IsList">True where the entries were written as a list, tried in order.</param>
    public sealed record Dynamic(IReadOnlyList<string> Entries, bool IsList) : PartValue<T>;
}
