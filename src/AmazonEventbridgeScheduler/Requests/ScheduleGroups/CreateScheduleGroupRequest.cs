using AmazonEventbridgeScheduler.Models;

namespace AmazonEventbridgeScheduler.Requests.ScheduleGroups;

/// <summary>
/// The inputs of the CreateScheduleGroup operation.
/// </summary>
public sealed record CreateScheduleGroupRequest
{
    /// <summary>
    /// The name of the schedule group that you are creating.
    /// </summary>
    public required string Name { get; init; }

    public ScheduleGroupsRequest? Body { get; init; }
}
