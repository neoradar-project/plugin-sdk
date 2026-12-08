using System;
using System.Collections.Generic;
using System.Linq;
using NeoRadar.PluginSdk.Profiles;

namespace NeoRadar.SamplePlugin.Tests.Fakes;

internal sealed class FakeProfilesApi : IProfilesApi
{
    public List<PackageProfile> Profiles { get; } = [];

    public IReadOnlyList<PackageProfile> GetProfiles() => Profiles;

    public IReadOnlyList<PackageProfile> GetRelatedProfiles() => [.. Profiles.Where(profile => profile.IsRelated && profile.IsOpen)];

    public PackageProfile? GetMainProfile() => Profiles.FirstOrDefault(profile => profile.IsMain);

    public bool OpenProfile(string id) => Find(id) is not null;

    public bool CloseProfile(string id) => Find(id) is { IsOpen: true, IsMain: false };

    public bool SwitchProfile(string id) => Find(id) is { IsOpen: true };

    private PackageProfile? Find(string id)
        => Profiles.FirstOrDefault(profile => string.Equals(profile.Id, id, StringComparison.OrdinalIgnoreCase));
}
