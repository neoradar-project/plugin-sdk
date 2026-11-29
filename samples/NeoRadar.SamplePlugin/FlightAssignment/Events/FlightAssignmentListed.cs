using System.Collections.Generic;

namespace NeoRadar.SamplePlugin.FlightAssignment.Events;

/// <summary>The flight assignment page described the selected flight's runway and SID options and its last write.</summary>
internal sealed record FlightAssignmentListed(IReadOnlyList<string> Lines);
