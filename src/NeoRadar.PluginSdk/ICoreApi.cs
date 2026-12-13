namespace NeoRadar.PluginSdk;

/// <summary>
/// Provides the host API a plugin receives in <see cref="BasePlugin.Initialize"/>.
/// </summary>
/// <remarks>
/// No member throws into a plugin. A query returns null or empty, a registration an empty id and a command false.
/// </remarks>
public interface ICoreApi
{
    /// <summary>
    /// Gets the API for the active package.
    /// </summary>
    Package.IPackageApi Package { get; }

    /// <summary>
    /// Gets the API for connected aircraft.
    /// </summary>
    Aircraft.IAircraftApi Aircraft { get; }

    /// <summary>
    /// Gets the API for filed flight plans.
    /// </summary>
    Flightplan.IFlightplanApi Flightplan { get; }

    /// <summary>
    /// Gets the API for connected controllers.
    /// </summary>
    Controller.IControllerApi Controller { get; }

    /// <summary>
    /// Gets the API for reading and writing controller-assigned aircraft state.
    /// </summary>
    ControllerData.IControllerDataApi ControllerData { get; }

    /// <summary>
    /// Gets the API for airport and runway configuration.
    /// </summary>
    Airport.IAirportApi Airport { get; }

    /// <summary>
    /// Gets the API for squawk providers.
    /// </summary>
    Squawk.ISquawkApi Squawk { get; }

    /// <summary>
    /// Gets the API for tag items and tag actions.
    /// </summary>
    Tag.ITagApi Tag { get; }

    /// <summary>
    /// Gets the API for writing to the plugin's log.
    /// </summary>
    Logger.ILoggerApi Logger { get; }

    /// <summary>
    /// Gets the API for the user's FSD connection.
    /// </summary>
    Fsd.IFsdApi Fsd { get; }

    /// <summary>
    /// Gets the API for text messages.
    /// </summary>
    Chat.IChatApi Chat { get; }

    /// <summary>
    /// Gets the API for drawing on radar screens.
    /// </summary>
    Rendering.IRenderingApi Rendering { get; }

    /// <summary>
    /// Gets the API for plugin windows.
    /// </summary>
    Window.IWindowApi Window { get; }

    /// <summary>
    /// Gets the API for playing sound files the plugin ships with.
    /// </summary>
    Sound.ISoundApi Sound { get; }

    /// <summary>
    /// Gets the API for reading and setting the selected aircraft.
    /// </summary>
    Focus.IFocusApi Focus { get; }

    /// <summary>
    /// Gets the API for read-only runway, navaid and airport lookups.
    /// </summary>
    Navdata.INavdataApi Navdata { get; }

    /// <summary>
    /// Gets the API for showing toasts in the client.
    /// </summary>
    Feedback.IFeedbackApi Feedback { get; }

    /// <summary>
    /// Gets the API for persisted settings scoped to the plugin or the active profile.
    /// </summary>
    Settings.ISettingsApi Settings { get; }

    /// <summary>
    /// Gets the API for entries the plugin adds to the client's plugin menu.
    /// </summary>
    Menu.IMenuApi Menu { get; }

    /// <summary>
    /// Gets the API for the client's theme colours.
    /// </summary>
    Theme.IThemeApi Theme { get; }

    /// <summary>
    /// Gets the API for typed values the plugin exports to package conditions.
    /// </summary>
    Expressions.IExpressionApi Expressions { get; }

    /// <summary>
    /// Gets the API for the trajectories and route ETAs the NeoRadar server predicts.
    /// </summary>
    Trajectory.ITrajectoryApi Trajectory { get; }

    /// <summary>
    /// Gets the API for the sectors a flight is predicted to cross.
    /// </summary>
    Sector.ISectorApi Sector { get; }

    /// <summary>
    /// Gets the API for a flight's coordination between sectors.
    /// </summary>
    Coordination.ICoordinationApi Coordination { get; }

    /// <summary>
    /// Gets the API for the active package's sectors, positions and fixes.
    /// </summary>
    Geography.IGeographyApi Geography { get; }

    /// <summary>
    /// Gets the API for the weather the client holds.
    /// </summary>
    Weather.IWeatherApi Weather { get; }

    /// <summary>
    /// Gets the API for panes built on the client's design blocks, the themes that hold them and the contracts they read.
    /// </summary>
    Designs.IDesignsApi Designs { get; }

    /// <summary>
    /// Gets the API for the active package's profiles: which are open, active, main and related, and opening, closing and switching them.
    /// </summary>
    Profiles.IProfilesApi Profiles { get; }

    /// <summary>
    /// Gets the API for the main radar window's display settings and open profiles.
    /// </summary>
    Display.IDisplayApi Display { get; }

    /// <summary>
    /// Gets the API for running the client's actions and reading their toggle states.
    /// </summary>
    Actions.IActionApi Actions { get; }
}
