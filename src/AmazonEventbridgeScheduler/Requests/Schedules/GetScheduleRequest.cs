namespace AmazonEventbridgeScheduler.Requests.Schedules;

/// <summary>
/// The inputs of the GetSchedule operation.
/// </summary>
public sealed record GetScheduleRequest
{
    /// <summary>
    /// The name of the schedule to retrieve.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The name of the schedule group associated with this schedule. If you omit this, EventBridge Scheduler assumes that the schedule is associated with the default group.
    /// </summary>
    public string? GroupName { get; init; }
}
