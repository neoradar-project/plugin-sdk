namespace NeoRadar.PluginSdk.Designs;

/// <summary>
/// Represents a condition in the package condition form, such as <c>["==", "key", "1"]</c>, read by the client.
/// </summary>
/// <remarks>The client parses it; one it cannot read, or longer than 4,096 characters, is a finding in the plugin's log.</remarks>
public sealed class Condition
{
    private Condition(string? json) => Json = json;

    /// <summary>
    /// Gets the condition that always holds.
    /// </summary>
    public static Condition Always { get; } = new(null);

    /// <summary>
    /// Gets the condition as written, or null for <see cref="Always"/>.
    /// </summary>
    public string? Json { get; }

    /// <summary>
    /// Creates a condition from its JSON as a package writes it.
    /// </summary>
    public static Condition Parse(string json) => new(json ?? string.Empty);
}
