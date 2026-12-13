namespace NeoRadar.PluginSdk.Profiles;

/// <summary>
/// Represents one profile of the active package and its place among the open profiles.
/// </summary>
/// <param name="Id">The profile's folders and its file's name without <c>.stp</c>, joined by '/', or its file's name alone at the package's root; unique within the package, and how every call names it.</param>
/// <param name="Name">The name written inside the profile, which the user sees; two profiles may share it.</param>
/// <param name="Folder">The folders the profile sits in under the package's profiles, joined by '/', or empty.</param>
/// <param name="IsOpen">Whether the profile has a tab open.</param>
/// <param name="IsActive">Whether the profile is the one the radar shows.</param>
/// <param name="IsMain">Whether the profile is the main profile, the one the others open beside.</param>
/// <param name="IsRelated">Whether the main profile lists the profile as related.</param>
/// <param name="TabIndex">The profile's place among the main radar window's tabs, from 0, or null when it is not open.</param>
public sealed record PackageProfile(string Id, string Name, string Folder, bool IsOpen, bool IsActive, bool IsMain, bool IsRelated, int? TabIndex);
