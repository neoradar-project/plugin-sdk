using System;
using System.Linq;
using NeoRadar.PluginSdk.Designs;
using Xunit;

namespace NeoRadar.PluginSdk.Tests.Designs.Wire;

public sealed class WireWordsTests
{
    // The one word with no spelling is the border join a design gets when it writes none; a length's unit is its suffix and a key is written by its name.
    [Fact]
    public void EveryWord_HasItsSpelling_ButTheUnwrittenJoin()
    {
        string[] unspelt =
        [
            .. typeof(PaneBuilder).Assembly.GetExportedTypes()
                .Where(type => type.IsEnum && type.Namespace == typeof(PaneBuilder).Namespace && type != typeof(LengthUnit) && type != typeof(DesignKey))
                .SelectMany(type => Enum.GetValues(type).Cast<object>())
                .Where(word => WireWords.Spell(word) is null)
                .Select(word => $"{word.GetType().Name}.{word}"),
        ];

        Assert.Equal(["BorderJoin.SidesRunFull"], unspelt);
    }
}
