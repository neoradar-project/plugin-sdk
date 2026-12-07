using System.Collections.Generic;

namespace NeoRadar.PluginSdk.Profiles;

/// <summary>
/// Provides the active package's profiles and opens, closes and switches them as the client's profile tabs do.
/// </summary>
/// <remarks>
/// A profile is named by its <see cref="PackageProfile.Id"/>, its folders and file name joined by '/', compared ignoring case;
/// a bare file name names only a profile at the package's root. Open, close and switch run on the UI thread after the call returns.
/// </remarks>
public interface IProfilesApi
{
    /// <summary>
    /// Gets every profile of the active package in the order of the client's profile picker dropdown, or empty when none is loaded.
    /// </summary>
    IReadOnlyList<PackageProfile> GetProfiles();

    /// <summary>
    /// Gets the open profiles the main profile lists as related, in the picker's order.
    /// </summary>
    IReadOnlyList<PackageProfile> GetRelatedProfiles();

    /// <summary>
    /// Gets the main profile, or null when none is open.
    /// </summary>
    PackageProfile? GetMainProfile();

    /// <summary>
    /// Opens a profile as the profile picker does, asking the user where the picker asks; an open profile becomes active.
    /// </summary>
    /// <returns><c>false</c> when the package has no such profile.</returns>
    bool OpenProfile(string id);

    /// <summary>
    /// Closes an open profile as its tab's close does.
    /// </summary>
    /// <returns><c>false</c> when the profile is not open or is the main profile, which is never closed.</returns>
    bool CloseProfile(string id);

    /// <summary>
    /// Makes an open profile the active one, as picking its tab does.
    /// </summary>
    /// <returns><c>false</c> when the profile is not open.</returns>
    bool SwitchProfile(string id);
}
