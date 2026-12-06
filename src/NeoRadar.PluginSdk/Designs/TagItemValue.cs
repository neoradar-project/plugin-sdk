using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a tag item field in one of the forms a package's labels file writes it.
/// </summary>
public abstract record TagItemValue
{
    private TagItemValue()
    {
    }

    /// <summary>
    /// Converts written text to a value read when the item is drawn.
    /// </summary>
    /// <param name="written">A key, a rule or text.</param>
    public static implicit operator TagItemValue(string written) => new Text(written);

    /// <summary>
    /// Converts a number to a value.
    /// </summary>
    /// <param name="number">The number.</param>
    public static implicit operator TagItemValue(double number) => new Number(number);

    /// <summary>
    /// Represents a number.
    /// </summary>
    /// <param name="Value">The number.</param>
    public sealed record Number(double Value) : TagItemValue;

    /// <summary>
    /// Represents a list of numbers, such as a colour's channels.
    /// </summary>
    /// <param name="Values">The numbers, in order.</param>
    public sealed record Numbers(IReadOnlyList<double> Values) : TagItemValue;

    /// <summary>
    /// Represents one written text: a key, a rule or text.
    /// </summary>
    /// <param name="Written">The text as written.</param>
    public sealed record Text(string Written) : TagItemValue;

    /// <summary>
    /// Represents entries tried in turn until one reads a value.
    /// </summary>
    /// <param name="Entries">The entries in order; a null entry reads empty.</param>
    public sealed record InTurn(IReadOnlyList<string?> Entries) : TagItemValue;
}

/// <summary>
/// Represents how a tag item shows an altitude: a mode, or a format of its own.
/// </summary>
public abstract record TagItemFormat
{
    private TagItemFormat()
    {
    }

    /// <summary>
    /// Represents an altitude at or below the transition altitude and a flight level above it, in the system's format.
    /// </summary>
    public sealed record Altitude : TagItemFormat;

    /// <summary>
    /// Represents a flight level always, in the system's above-transition format.
    /// </summary>
    public sealed record FlightLevel : TagItemFormat;

    /// <summary>
    /// Represents a format of the item's own.
    /// </summary>
    /// <param name="Format">The format.</param>
    public sealed record Inline(AltitudeFormat Format) : TagItemFormat;
}

/// <summary>
/// Represents an altitude format: one band below the transition altitude and one above it.
/// </summary>
/// <param name="BelowTransition">The band an altitude is shown in, or null for none.</param>
/// <param name="AboveTransition">The band a flight level is shown in, or null for none.</param>
public sealed record AltitudeFormat(AltitudeFormatBand? BelowTransition, AltitudeFormatBand? AboveTransition);

/// <summary>
/// Represents one band of an altitude format.
/// </summary>
/// <param name="Prefix">The text before the digits, or null for none.</param>
/// <param name="Suffix">The text after the digits, or null for none.</param>
/// <param name="Digits">The fewest digits shown, in hundreds of feet and padded with zeros, 1 to 5; null for the band's default.</param>
public sealed record AltitudeFormatBand(string? Prefix, string? Suffix, int? Digits);
