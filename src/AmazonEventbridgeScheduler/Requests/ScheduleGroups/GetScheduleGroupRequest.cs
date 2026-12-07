namespace AmazonEventbridgeScheduler.Requests.ScheduleGroups;

/// <summary>
/// The inputs of the GetScheduleGroup operation.
/// </summary>
public sealed record GetScheduleGroupRequest
{
    /// <summary>
    /// The name of the schedule group to retrieve.
    /// </summary>
    public required string Name { get; init; }
}
