using System.Collections.Generic;
using Xunit;

namespace NeoRadar.PluginSdk.Tests;

// The host leaves a member it cannot fill at its default, so a default is what a plugin reads for "not there".
public sealed class ReadModelDefaultsTests
{
    [Fact]
    public void Flightplan_EquipmentAndTypeMembers_DefaultToUnknown()
    {
        Flightplan.Flightplan plan = new();

        Assert.Null(plan.IsRvsm);
        Assert.Equal(Flightplan.SurveillanceCapability.Unknown, plan.SurveillanceCapability);
        Assert.Null(plan.IsJet);
        Assert.Null(plan.Dimensions);
    }

    [Fact]
    public void DisplayAndActionModels_DefaultToEmptyNamesAndNoArguments()
    {
        Display.DisplaySettings settings = new();
        Display.OpenProfile profile = new();
        Actions.ClientAction action = new();

        Assert.Equal(string.Empty, settings.ProfileName);
        Assert.Null(settings.LowerLevel);
        Assert.Null(settings.UpperLevel);
        Assert.Equal(Display.SpeedVectorUnit.NauticalMiles, settings.SpeedVectorUnit);
        Assert.Equal(string.Empty, profile.Name);
        Assert.Equal(string.Empty, action.Name);
        Assert.Empty(action.Arguments);
    }

    [Fact]
    public void AircraftDimensions_DefaultToZero()
    {
        Flightplan.AircraftDimensions dimensions = new();

        Assert.Equal(0, dimensions.WingspanMetres);
        Assert.Equal(0, dimensions.LengthMetres);
        Assert.Equal(0, dimensions.GearWidthMetres);
    }

    // The values cross the plugin ABI as integers.
    [Fact]
    public void SurveillanceCapability_ValuesArePinned()
    {
        Assert.Equal(0, (int)Flightplan.SurveillanceCapability.None);
        Assert.Equal(1, (int)Flightplan.SurveillanceCapability.ModeA);
        Assert.Equal(2, (int)Flightplan.SurveillanceCapability.ModeC);
        Assert.Equal(3, (int)Flightplan.SurveillanceCapability.ModeS);
        Assert.Equal(4, (int)Flightplan.SurveillanceCapability.ModeSAdsb);
        Assert.Equal(5, (int)Flightplan.SurveillanceCapability.Unknown);
    }

    // A positional construction from before the init members still compiles and leaves them at their defaults.
    [Fact]
    public void Controller_InitMembers_DefaultToEmpty()
    {
        Controller.Controller controller = new(
            "EGLL_TWR", "Name", "1", Controller.Rating.S2, Controller.FacilityType.TWR, 51.4, -0.4,
            new[] { 118500 }, new List<string>(), string.Empty, true, false, "UK");

        Assert.Equal(string.Empty, controller.PositionId);
        Assert.Null(controller.PrimaryFrequency);
        Assert.Equal(0, controller.VisibilityRange);
        Assert.Empty(controller.Capabilities);
    }

    [Fact]
    public void ControllerDataModel_Monitoring_DefaultsToNone()
    {
        ControllerData.ControllerDataModel model = new(
            "BAW123", 0, string.Empty, 0, 0, 0, 0, string.Empty, string.Empty, string.Empty, false, false,
            string.Empty, string.Empty, default, default, default);

        Assert.Equal(ControllerData.MonitoringFlags.None, model.Monitoring);
    }

    [Fact]
    public void MonitoringFlags_ValuesArePinnedBits()
    {
        Assert.Equal(0, (int)ControllerData.MonitoringFlags.None);
        Assert.Equal(1, (int)ControllerData.MonitoringFlags.Ram);
        Assert.Equal(2, (int)ControllerData.MonitoringFlags.Clam);
        Assert.Equal(4, (int)ControllerData.MonitoringFlags.LevelBust);
        Assert.Equal(8, (int)ControllerData.MonitoringFlags.OffPlanLevel);
        Assert.Equal(16, (int)ControllerData.MonitoringFlags.OffPlanLateral);
        Assert.Equal(32, (int)ControllerData.MonitoringFlags.OffPlanTiming);
    }

    [Fact]
    public void Trajectory_DefaultsToAnEmptyExpectedTrajectory()
    {
        Trajectory.Trajectory trajectory = new();

        Assert.Equal(string.Empty, trajectory.Callsign);
        Assert.Equal(Trajectory.TrajectoryProduct.Expected, trajectory.Product);
        Assert.Null(trajectory.Confidence);
        Assert.Equal(default, trajectory.ComputedAtUtc);
        Assert.Null(trajectory.T0Utc);
        Assert.Empty(trajectory.Points);
        Assert.Empty(trajectory.VerticalFeatures);
    }

    [Fact]
    public void TrajectoryPoint_DefaultsToAnUnknownPhaseWithNoKindOrIdentifier()
    {
        Trajectory.TrajectoryPoint point = new();

        Assert.Null(point.TimeUtc);
        Assert.Equal(Trajectory.FlightPhase.Unknown, point.Phase);
        Assert.Null(point.Kind);
        Assert.Null(point.Identifier);
    }

    [Fact]
    public void RouteEta_DefaultsToNoTimeOrLevel()
    {
        Trajectory.RouteEta eta = new();

        Assert.Equal(string.Empty, eta.Identifier);
        Assert.Null(eta.EtaUtc);
        Assert.Null(eta.PlannedLevelFeet);
    }

    [Fact]
    public void TrajectoryEnums_ValuesArePinned()
    {
        Assert.Equal(new[] { 0, 1, 2 }, new[]
        {
            (int)Trajectory.TrajectoryProduct.Expected,
            (int)Trajectory.TrajectoryProduct.Planned,
            (int)Trajectory.TrajectoryProduct.Filed,
        });
        Assert.Equal(new[] { 0, 1 }, new[]
        {
            (int)Trajectory.PredictionConfidence.Normal,
            (int)Trajectory.PredictionConfidence.Reduced,
        });
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, new[]
        {
            (int)Trajectory.FlightPhase.Unknown,
            (int)Trajectory.FlightPhase.Ground,
            (int)Trajectory.FlightPhase.Climb,
            (int)Trajectory.FlightPhase.Cruise,
            (int)Trajectory.FlightPhase.Descent,
        });
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, new[]
        {
            (int)Trajectory.TrajectoryPointKind.Start,
            (int)Trajectory.TrajectoryPointKind.Waypoint,
            (int)Trajectory.TrajectoryPointKind.TopOfClimb,
            (int)Trajectory.TrajectoryPointKind.TopOfDescent,
            (int)Trajectory.TrajectoryPointKind.ProfileBreak,
        });
        Assert.Equal(new[] { 0, 1, 2, 3 }, new[]
        {
            (int)Trajectory.VerticalFeatureKind.TopOfClimb,
            (int)Trajectory.VerticalFeatureKind.TopOfDescent,
            (int)Trajectory.VerticalFeatureKind.LevelOff,
            (int)Trajectory.VerticalFeatureKind.LevelChange,
        });
    }

    [Fact]
    public void PredictedSector_DefaultsToAnUnownedSectorWithNoEntryTime()
    {
        Sector.PredictedSector sector = new();

        Assert.Equal(string.Empty, sector.SectorId);
        Assert.Equal(string.Empty, sector.OwnerCallsign);
        Assert.Null(sector.EntryUtc);
    }

    [Fact]
    public void CoordinationSummary_DefaultsToNoBoundariesOrControllers()
    {
        Coordination.CoordinationSummary summary = new();

        Assert.Equal(string.Empty, summary.CurrentSectorId);
        Assert.Equal(string.Empty, summary.CurrentOwnerCallsign);
        Assert.Null(summary.Entry);
        Assert.Null(summary.Exit);
        Assert.Equal(string.Empty, summary.NextOwnerCallsign);
        Assert.Empty(summary.UpcomingControllers);
        Assert.Equal(string.Empty, summary.FirExitPoint);
        Assert.Null(summary.FirExitTimeUtc);
    }

    [Fact]
    public void CoordinationBoundary_DefaultsToAComputedLevelWithNoAgreement()
    {
        Coordination.CoordinationBoundary boundary = new();

        Assert.Equal(string.Empty, boundary.Fix);
        Assert.Null(boundary.AgreedLevelFeet);
        Assert.Null(boundary.TimeUtc);
        Assert.Equal(Coordination.CoordinationLevelSource.Computed, boundary.LevelSource);
        Assert.False(boundary.IsShown);
        Assert.False(boundary.IsReceiverHeld);
        Assert.False(boundary.IsVertical);
    }

    [Fact]
    public void CoordinationLevelSource_ValuesArePinned()
        => Assert.Equal(new[] { 0, 1, 2, 3 }, new[]
        {
            (int)Coordination.CoordinationLevelSource.Computed,
            (int)Coordination.CoordinationLevelSource.Planned,
            (int)Coordination.CoordinationLevelSource.Agreed,
            (int)Coordination.CoordinationLevelSource.Negotiated,
        });

    [Fact]
    public void GeographyRecords_DefaultToEmpty()
    {
        Geography.SectorInfo sector = new();
        Geography.VolumeInfo volume = new();
        Geography.PositionInfo position = new();

        Assert.Equal(string.Empty, sector.Id);
        Assert.Null(sector.FrequencyKhz);
        Assert.Empty(sector.Volumes);
        Assert.Equal(string.Empty, volume.Id);
        Assert.Empty(volume.Owners);
        Assert.Empty(volume.Boundary);
        Assert.Equal(string.Empty, position.Id);
        Assert.Equal(string.Empty, position.Callsign);
        Assert.Null(position.FrequencyKhz);
        Assert.Empty(position.SectorIds);
    }

    [Fact]
    public void WeatherRecords_DefaultToEmpty()
    {
        Weather.Metar metar = new();
        Weather.QnhReading qnh = new();

        Assert.Equal(string.Empty, metar.Icao);
        Assert.Equal(string.Empty, metar.RawText);
        Assert.Equal(default, metar.RetrievedAtUtc);
        Assert.Equal(string.Empty, qnh.SourceIcao);
        Assert.Equal(0, qnh.QnhHpa);
    }

    [Fact]
    public void CoordinationProposal_DefaultsToAnOpenLevelProposalNamingNothing()
    {
        Coordination.CoordinationProposal proposal = new();

        Assert.Equal(string.Empty, proposal.ProposalIdentifier);
        Assert.Equal(Coordination.CoordinationProposalKind.Level, proposal.Kind);
        Assert.Null(proposal.Side);
        Assert.Equal(Coordination.CoordinationProposalStatus.Proposed, proposal.Status);
        Assert.Equal(string.Empty, proposal.Fix);
        Assert.Null(proposal.LevelFeet);
        Assert.Equal(string.Empty, proposal.NextController);
        Assert.Equal(string.Empty, proposal.CountersProposalIdentifier);
        Assert.Equal(string.Empty, proposal.DecidedBy);
    }

    // The values cross the plugin ABI as integers.
    [Fact]
    public void CoordinationProposalEnums_ValuesArePinned()
    {
        Assert.Equal(0, (int)Coordination.CoordinationProposalKind.Level);
        Assert.Equal(1, (int)Coordination.CoordinationProposalKind.Point);
        Assert.Equal(2, (int)Coordination.CoordinationProposalKind.NextController);
        Assert.Equal(0, (int)Coordination.CoordinationSide.Entry);
        Assert.Equal(1, (int)Coordination.CoordinationSide.Exit);
        Assert.Equal(0, (int)Coordination.CoordinationProposalStatus.Proposed);
        Assert.Equal(1, (int)Coordination.CoordinationProposalStatus.Accepted);
        Assert.Equal(2, (int)Coordination.CoordinationProposalStatus.Refused);
    }
}
