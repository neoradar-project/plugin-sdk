namespace NeoRadar.PluginSdk.Flightplan;

/// <summary>
/// Represents a runway a flight can be given, as the client's own runway menu offers it.
/// </summary>
/// <param name="Runway">The runway designator, such as "27R".</param>
/// <param name="Assigned">True when the flight is already given this runway.</param>
/// <param name="Active">True when the airport has this runway active for the flight's role.</param>
public sealed record RunwayOption(string Runway, bool Assigned, bool Active);

/// <summary>
/// Represents a SID or STAR a flight can be given off one runway, as the client's own procedure menu offers it.
/// </summary>
/// <param name="Name">The procedure's name, such as "MAXIT1F".</param>
/// <param name="Assigned">True when the flight is already given this procedure.</param>
/// <param name="Suggested">True when the server suggests this procedure for the flight.</param>
public sealed record ProcedureOption(string Name, bool Assigned, bool Suggested);
