namespace NeoRadar.PluginSdk.Profiles;

/// <summary>
/// Represents one profile of the active package and its place among the open profiles.
/// </summary>
/// <param name="Id">The profile's folders and name joined by '/', or its name alone at the package's root; how every call names it.</param>
/// <param name="Name">The profile's name, as the package spells it.</param>
/// <param name="Folder">The folders the profile sits in under the package's profiles, joined by '/', or empty.</param>
/// <param name="IsOpen">Whether the profile has a tab open.</param>
/// <param name="IsActive">Whether the profile is the one the radar shows.</param>
/// <param name="IsMain">Whether the profile is the main profile, the one the others open beside.</param>
/// <param name="IsRelated">Whether the main profile lists the profile as related.</param>
public sealed record PackageProfile(string Id, string Name, string Folder, bool IsOpen, bool IsActive, bool IsMain, bool IsRelated);
