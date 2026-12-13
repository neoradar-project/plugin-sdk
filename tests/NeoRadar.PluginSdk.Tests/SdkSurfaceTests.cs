using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Xunit;

namespace NeoRadar.PluginSdk.Tests;

// Shape tests for host-implemented interfaces; a change here must reach the client adapters and SDK version.
public sealed class SdkSurfaceTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    // The provider is async only, because a synchronous call would block the host's allocation path.
    [Fact]
    public void SquawkProvider_ExposesTheAsyncMethodAndNothingElse()
    {
        MethodInfo[] methods = typeof(Squawk.ISquawkProvider).GetMethods(Declared);
        string[] plainMethods = methods
            .Where(m => !m.IsSpecialName)
            .Select(m => m.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        string[] properties = typeof(Squawk.ISquawkProvider).GetProperties(Declared)
            .Select(p => p.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[] { "GenerateSquawkAsync" }, plainMethods);
        Assert.Equal(new[] { "Priority", "ProviderName" }, properties);
    }

    [Fact]
    public void SquawkProvider_GenerateSquawkAsync_TakesACancellationToken()
    {
        MethodInfo method = typeof(Squawk.ISquawkProvider).GetMethod(nameof(Squawk.ISquawkProvider.GenerateSquawkAsync))!;
        Type[] parameters = method.GetParameters().Select(p => p.ParameterType).ToArray();

        Assert.Equal(typeof(System.Threading.Tasks.Task<string>), method.ReturnType);
        Assert.Equal(
            new[]
            {
                typeof(string),
                typeof(Aircraft.Aircraft),
                typeof(Flightplan.Flightplan),
                typeof(System.Threading.CancellationToken),
            },
            parameters);
    }

    [Fact]
    public void CoreApi_ExposesEverySubApi()
    {
        string[] expected =
        {
            "Package",
            "Aircraft",
            "Flightplan",
            "Controller",
            "ControllerData",
            "Airport",
            "Squawk",
            "Tag",
            "Logger",
            "Fsd",
            "Chat",
            "Rendering",
            "Window",
            "Sound",
            "Focus",
            "Navdata",
            "Feedback",
            "Settings",
            "Menu",
            "Theme",
            "Expressions",
            "Trajectory",
            "Sector",
            "Coordination",
            "Geography",
            "Weather",
            "Designs",
            "Profiles",
            "Display",
            "Actions",
        };

        string[] actual = typeof(ICoreApi).GetProperties(Declared).Select(p => p.Name).ToArray();

        Assert.Equal(30, expected.Length);
        Assert.Equal(
            expected.OrderBy(n => n, StringComparer.Ordinal),
            actual.OrderBy(n => n, StringComparer.Ordinal));
    }

    [Fact]
    public void SettingsApi_ExposesBothScopesAndTheActiveProfile()
    {
        string[] methods = typeof(Settings.ISettingsApi).GetMethods(Declared)
            .Where(m => !m.IsSpecialName)
            .Select(m => m.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        string[] properties = typeof(Settings.ISettingsApi).GetProperties(Declared)
            .Select(p => p.Name)
            .ToArray();

        Assert.Equal(
            new[] { "Get", "GetForProfile", "Keys", "Remove", "RemoveForProfile", "Set", "SetForProfile" },
            methods);
        Assert.Equal(new[] { "ActiveProfile" }, properties);
    }

    [Fact]
    public void MenuApi_ExposesRegisterUpdateAndRemove()
    {
        string[] methods = typeof(Menu.IMenuApi).GetMethods(Declared)
            .Select(m => m.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[] { "RegisterMenuItem", "RemoveMenuItem", "UpdateMenuItem" }, methods);
    }

    // One push per value type and scope: a plugin cannot push text at a boolean by picking a string.
    [Fact]
    public void ExpressionApi_ExposesDeclareAndATypedPushPerScope()
    {
        string[] signatures = typeof(Expressions.IExpressionApi).GetMethods(Declared)
            .Select(m => $"{m.ReturnType.Name} {m.Name}({string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name))})")
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(
            new[]
            {
                "Boolean Push(String, String, Boolean)",
                "Boolean Push(String, String, Double)",
                "Boolean Push(String, String, String)",
                "Boolean PushSession(String, Boolean)",
                "Boolean PushSession(String, Double)",
                "Boolean PushSession(String, String)",
                "String Declare(ExpressionDefinition)",
            },
            signatures);
    }

    // The palette is read at call time, so a plugin cannot hold a stale copy across a theme change.
    [Fact]
    public void ThemeApi_ExposesGetPaletteOnly()
    {
        MethodInfo[] methods = typeof(Theme.IThemeApi).GetMethods(Declared);

        Assert.Equal(new[] { "GetPalette" }, methods.Select(m => m.Name).ToArray());
        Assert.Equal(typeof(Theme.ThemePalette), methods[0].ReturnType);
        Assert.Empty(methods[0].GetParameters());
    }

    // Each mutation member lets a plugin rebuild a window in place and needs a host command and ABI entry.
    [Fact]
    public void WindowInterface_DeclaresTheMutationMembers()
    {
        string[] names = typeof(Window.IWindowInterface).GetMethods(Declared)
            .Select(m => m.Name)
            .ToArray();

        Assert.Contains("SetElementVisible", names);
        Assert.Contains("SetElementEnabled", names);
        Assert.Contains("SetElementStyle", names);
        Assert.Contains("ReplaceChildren", names);
        Assert.Contains("AppendChild", names);
        Assert.Contains("RemoveChild", names);
        Assert.Contains("SetSelectedIndex", names);
        Assert.Contains("SetChecked", names);
        Assert.Contains("SetOptions", names);
        Assert.Contains("SetTableRows", names);
        Assert.Contains("SetTableSelection", names);
    }

    [Fact]
    public void WindowInterface_MutationMembersTakeAHandleAndReturnBool()
    {
        string[] mutations =
        {
            "SetElementVisible",
            "SetElementEnabled",
            "SetElementStyle",
            "ReplaceChildren",
            "AppendChild",
            "RemoveChild",
            "SetSelectedIndex",
            "SetChecked",
            "SetOptions",
            "SetTableRows",
            "SetTableSelection",
        };

        foreach (string name in mutations)
        {
            MethodInfo method = typeof(Window.IWindowInterface).GetMethod(name)!;

            Assert.Equal(typeof(bool), method.ReturnType);
            Assert.Equal(typeof(Window.WindowHandle), method.GetParameters()[0].ParameterType);
            Assert.Equal(typeof(string), method.GetParameters()[1].ParameterType);
        }
    }

    [Fact]
    public void BasePlugin_DeclaresTheProfileTimerAndMenuHandlers()
    {
        Assert.Equal(
            typeof(Settings.ActiveProfileChangedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnActiveProfileChanged))!.GetParameters()[0].ParameterType);
        Assert.Equal(
            typeof(Timer.TimerEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnTimer))!.GetParameters()[0].ParameterType);
        Assert.Equal(
            typeof(Menu.MenuItemClickedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnMenuItemClicked))!.GetParameters()[0].ParameterType);
    }

    [Fact]
    public void BasePlugin_DeclaresTheTrajectoryAndMetarHandlers()
    {
        Assert.Equal(
            typeof(Trajectory.TrajectoryUpdatedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnTrajectoryUpdated))!.GetParameters()[0].ParameterType);
        Assert.Equal(
            typeof(Weather.MetarUpdatedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnMetarUpdated))!.GetParameters()[0].ParameterType);
    }

    [Fact]
    public void BasePlugin_DeclaresTheDisplayAndActionHandlers()
    {
        Assert.Equal(
            typeof(Display.DisplaySettingsChangedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnDisplaySettingsChanged))!.GetParameters()[0].ParameterType);
        Assert.Equal(
            typeof(Display.OpenProfilesChangedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnOpenProfilesChanged))!.GetParameters()[0].ParameterType);
        Assert.Equal(
            typeof(Actions.ActionStateChangedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnActionStateChanged))!.GetParameters()[0].ParameterType);
    }

    [Fact]
    public void DisplayApi_ExposesTheSettings_TheOpenProfiles_AndOneSetterPerTitleBarControl()
    {
        string[] expected =
        [
            "GetSettings", "GetOpenProfiles", "SetSpeedVector", "SetLowerLevel", "SetUpperLevel", "SetTransitionAltitude",
            "SetFilter", "SelectProfile",
        ];

        string[] actual = typeof(Display.IDisplayApi).GetMethods().Select(m => m.Name).ToArray();

        Assert.Equal(expected.OrderBy(n => n, StringComparer.Ordinal), actual.OrderBy(n => n, StringComparer.Ordinal));
        Assert.All(
            typeof(Display.IDisplayApi).GetMethods().Where(m => m.Name.StartsWith("Set", StringComparison.Ordinal) || m.Name == "SelectProfile"),
            m => Assert.Equal(typeof(bool), m.ReturnType));
    }

    [Fact]
    public void ActionApi_ExposesTheList_Run_AndTheToggleState()
    {
        string[] actual = typeof(Actions.IActionApi).GetMethods().Select(m => m.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();

        Assert.Equal(["GetActions", "IsOn", "Run"], actual);
        Assert.Equal(typeof(bool?), typeof(Actions.IActionApi).GetMethod("IsOn")!.ReturnType);
    }

    [Fact]
    public void TrajectoryApi_ExposesTheTrajectoryEtasAndInterest()
        => Assert.Equal(
            new[]
            {
                "Boolean ReleaseInterest(String)",
                "Boolean RequestInterest(String)",
                "IReadOnlyList`1 GetRouteEtas(String)",
                "Trajectory GetTrajectory(String, TrajectoryProduct)",
            },
            Signatures(typeof(Trajectory.ITrajectoryApi)));

    [Fact]
    public void SectorApi_ExposesTheSequenceOnly()
        => Assert.Equal(new[] { "IReadOnlyList`1 GetSequence(String)" }, Signatures(typeof(Sector.ISectorApi)));

    [Fact]
    public void CoordinationApi_ExposesTheSummary_TheProposals_AndTheWritesTheMenusOffer()
        => Assert.Equal(
            new[]
            {
                "Boolean ProposeLevel(String, String, CoordinationBoundary, Int32)",
                "Boolean ProposeNextController(String, String)",
                "Boolean ProposePoint(String, String, CoordinationBoundary, String)",
                "Boolean Respond(String, Boolean, Nullable`1, String)",
                "Boolean Withdraw(String)",
                "CoordinationSummary GetSummary(String)",
                "IReadOnlyList`1 GetProposals(String)",
            },
            Signatures(typeof(Coordination.ICoordinationApi)));

    [Fact]
    public void GeographyApi_ExposesSectorsPositionsAndFixes()
        => Assert.Equal(
            new[]
            {
                "IReadOnlyList`1 GetPositions()",
                "IReadOnlyList`1 GetSectors()",
                "Position FindFix(String, Nullable`1, Nullable`1)",
            },
            Signatures(typeof(Geography.IGeographyApi)));

    [Fact]
    public void GeographyApi_FindFix_DefaultsTheReferenceToNone()
    {
        ParameterInfo[] parameters = typeof(Geography.IGeographyApi)
            .GetMethod(nameof(Geography.IGeographyApi.FindFix))!
            .GetParameters();

        Assert.False(parameters[0].HasDefaultValue);
        Assert.True(parameters[1].HasDefaultValue);
        Assert.Null(parameters[1].DefaultValue);
        Assert.True(parameters[2].HasDefaultValue);
        Assert.Null(parameters[2].DefaultValue);
    }

    [Fact]
    public void ProfilesApi_ListsTheProfiles_AndOpensClosesAndSwitchesThem()
        => Assert.Equal(
            new[]
            {
                "Boolean CloseProfile(String)",
                "Boolean OpenProfile(String)",
                "Boolean SwitchProfile(String)",
                "IReadOnlyList`1 GetProfiles()",
                "IReadOnlyList`1 GetRelatedProfiles()",
                "PackageProfile GetMainProfile()",
            },
            Signatures(typeof(Profiles.IProfilesApi)));

    [Fact]
    public void BasePlugin_DeclaresTheProfilesChangedHandler()
        => Assert.Equal(
            typeof(Profiles.ProfilesChangedEvent),
            typeof(BasePlugin).GetMethod(nameof(BasePlugin.OnProfilesChanged))!.GetParameters()[0].ParameterType);

    [Fact]
    public void WeatherApi_ExposesMetarQnhAndTransition()
        => Assert.Equal(
            new[]
            {
                "Metar GetMetar(String)",
                "Nullable`1 GetTransitionAltitudeAt(Double, Double)",
                "Nullable`1 GetTransitionLevel(String)",
                "QnhReading GetQnhAt(Double, Double)",
            },
            Signatures(typeof(Weather.IWeatherApi)));

    [Fact]
    public void AircraftApi_ExposesTheHistory()
    {
        MethodInfo method = typeof(Aircraft.IAircraftApi).GetMethod(nameof(Aircraft.IAircraftApi.GetHistory))!;

        Assert.Equal(typeof(IReadOnlyList<Aircraft.Position>), method.ReturnType);
        Assert.Equal(new[] { typeof(string), typeof(int) }, method.GetParameters().Select(p => p.ParameterType).ToArray());
    }

    [Fact]
    public void ControllerApi_ExposesTheLookupByPosition()
    {
        MethodInfo method = typeof(Controller.IControllerApi).GetMethod(nameof(Controller.IControllerApi.GetByPositionId))!;

        Assert.Equal(typeof(Controller.Controller), method.ReturnType);
        Assert.Equal(new[] { typeof(string) }, method.GetParameters().Select(p => p.ParameterType).ToArray());
    }

    private static string[] Signatures(Type api)
        => api.GetMethods(Declared)
            .Select(m => $"{m.ReturnType.Name} {m.Name}({string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name))})")
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

    // The values cross the ABI as one byte, so they are a wire contract with the client.
    [Fact]
    public void TextAlign_ValuesArePinnedToTheWireBytes()
    {
        Assert.Equal(typeof(byte), Enum.GetUnderlyingType(typeof(Rendering.TextAlign)));
        Assert.Equal(0, (byte)Rendering.TextAlign.Left);
        Assert.Equal(1, (byte)Rendering.TextAlign.Center);
        Assert.Equal(2, (byte)Rendering.TextAlign.Right);
        Assert.Equal(
            new[] { "Left", "Center", "Right" },
            Enum.GetNames<Rendering.TextAlign>());
    }

    // Align is a trailing optional parameter, so plugins built against the older signature still bind.
    [Theory]
    [InlineData(nameof(Rendering.IPluginGraphics.AddScreenText))]
    [InlineData(nameof(Rendering.IPluginGraphics.AddWorldText))]
    public void TextAdders_TakeAnOptionalTrailingAlign(string methodName)
    {
        MethodInfo method = typeof(Rendering.IPluginGraphics).GetMethod(methodName)!;
        ParameterInfo[] parameters = method.GetParameters();
        ParameterInfo align = parameters[^1];
        ParameterInfo fontSize = parameters[^2];

        Assert.Equal("align", align.Name);
        Assert.Equal(typeof(Rendering.TextAlign), align.ParameterType);
        Assert.True(align.HasDefaultValue);
        Assert.Equal(Rendering.TextAlign.Left, (Rendering.TextAlign)align.DefaultValue!);

        Assert.Equal("fontSize", fontSize.Name);
        Assert.True(fontSize.HasDefaultValue);
        Assert.Equal(12f, (float)fontSize.DefaultValue!);
    }

    [Fact]
    public void TextVerticalAlign_IsAByteEnumInDeclaredOrder()
    {
        Assert.Equal(typeof(byte), Enum.GetUnderlyingType(typeof(Rendering.TextVerticalAlign)));
        Assert.Equal(0, (byte)Rendering.TextVerticalAlign.Top);
        Assert.Equal(1, (byte)Rendering.TextVerticalAlign.Middle);
        Assert.Equal(2, (byte)Rendering.TextVerticalAlign.Bottom);
        Assert.Equal(
            new[] { "Top", "Middle", "Bottom" },
            Enum.GetNames<Rendering.TextVerticalAlign>());
    }

    // The host centres cell text from real font metrics, which a plugin cannot reproduce.
    [Fact]
    public void PluginGraphics_LaysTextOutInARectangleCentredByDefault()
    {
        MethodInfo method = typeof(Rendering.IPluginGraphics)
            .GetMethod(nameof(Rendering.IPluginGraphics.AddScreenTextInRect))!;
        ParameterInfo[] parameters = method.GetParameters();

        Assert.Equal(typeof(Rendering.GraphicsObjectRef), method.ReturnType);
        Assert.Equal(
            new[] { "bounds", "text", "color", "fontSize", "align", "verticalAlign" },
            parameters.Select(p => p.Name).ToArray());
        Assert.Equal(typeof(Rendering.Rect), parameters[0].ParameterType);
        Assert.Equal(12f, (float)parameters[3].DefaultValue!);
        Assert.Equal(Rendering.TextAlign.Center, (Rendering.TextAlign)parameters[4].DefaultValue!);
        Assert.Equal(
            Rendering.TextVerticalAlign.Middle,
            (Rendering.TextVerticalAlign)parameters[5].DefaultValue!);
    }

    // The host measures real glyphs, so a plugin need not estimate text width to centre it.
    [Fact]
    public void PluginGraphics_MeasuresScreenTextSynchronously()
    {
        MethodInfo method = typeof(Rendering.IPluginGraphics)
            .GetMethod(nameof(Rendering.IPluginGraphics.MeasureScreenText))!;

        Assert.Equal(typeof(System.Numerics.Vector2), method.ReturnType);
        Assert.Equal(
            new[] { typeof(string), typeof(float) },
            method.GetParameters().Select(p => p.ParameterType).ToArray());
        Assert.Equal(new[] { "text", "fontSize" }, method.GetParameters().Select(p => p.Name).ToArray());
    }

    // IPluginGraphics.BringToFront orders objects within one screen; this orders whole screens.
    [Fact]
    public void RenderingInterface_RaisesAWholeScreen()
    {
        MethodInfo method = typeof(Rendering.IRenderingInterface)
            .GetMethod(nameof(Rendering.IRenderingInterface.BringScreenToFront))!;

        Assert.Equal(typeof(bool), method.ReturnType);
        Assert.Equal(new[] { typeof(Rendering.ScreenHandle) }, method.GetParameters().Select(p => p.ParameterType).ToArray());
        Assert.Equal(new[] { "handle" }, method.GetParameters().Select(p => p.Name).ToArray());
    }

    // Default-implemented, so a host that predates it stays loadable and simply declines.
    [Fact]
    public void RenderingInterface_BringScreenToFront_DefaultsToDeclining()
    {
        Rendering.IRenderingInterface rendering = new ScreenOrderStub();

        Assert.False(rendering.BringScreenToFront(new Rendering.ScreenHandle(1UL)));
    }

    private sealed class ScreenOrderStub : Rendering.IRenderingInterface
    {
        public Rendering.ScreenHandle RegisterScreen(
            Rendering.ScreenDefinition definition, Rendering.IPluginScreenRenderer renderer)
            => Rendering.ScreenHandle.Invalid;

        public bool UnregisterScreen(Rendering.ScreenHandle handle) => false;

        public bool SetScreenEnabled(Rendering.ScreenHandle handle, bool enabled) => false;

        public bool IsScreenEnabled(Rendering.ScreenHandle handle) => false;

        public Rendering.IPluginGraphics? Graphics(Rendering.ScreenHandle handle) => null;
    }

    // The retained-mode IPluginGraphics is the only drawing path, with no queue-based Draw members.
    [Fact]
    public void RenderingInterface_DeclaresNoLegacyDrawMembers()
    {
        IEnumerable<string> members = typeof(Rendering.IRenderingInterface)
            .GetMembers(Declared)
            .Select(m => m.Name)
            .Where(n => n.StartsWith("Draw", StringComparison.Ordinal));

        Assert.Empty(members);
    }

    // A built pane crosses to the host as a recording only the plugin runtime reads; an image's bytes are a file, not the wire.
    [Fact]
    public void Designs_NoPublicMemberTakesOrReturnsWireBytes()
    {
        Type[] bytes = [typeof(byte[]), typeof(ReadOnlyMemory<byte>), typeof(Memory<byte>), typeof(ReadOnlySpan<byte>), typeof(Span<byte>)];
        string[] offenders = typeof(ICoreApi).Assembly.GetExportedTypes()
            .Where(t => t.Namespace == "NeoRadar.PluginSdk.Designs" && t != typeof(NeoRadar.PluginSdk.Designs.DesignAsset))
            .SelectMany(t => t.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => m switch
            {
                MethodBase method => method.GetParameters().Any(p => bytes.Contains(p.ParameterType))
                    || (method is MethodInfo info && bytes.Contains(info.ReturnType)),
                PropertyInfo property => bytes.Contains(property.PropertyType),
                FieldInfo field => bytes.Contains(field.FieldType),
                _ => false,
            })
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}")
            .ToArray();

        Assert.Empty(offenders);
    }
}
