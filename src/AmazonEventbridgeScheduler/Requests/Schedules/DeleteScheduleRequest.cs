namespace AmazonEventbridgeScheduler.Requests.Schedules;

/// <summary>
/// The inputs of the DeleteSchedule operation.
/// </summary>
public sealed record DeleteScheduleRequest
{
    /// <summary>
    /// The name of the schedule to delete.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The name of the schedule group associated with this schedule. If you omit this, the default schedule group is used.
    /// </summary>
    public string? GroupName { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier you provide to ensure the idempotency of the request. If you do not specify a client token, EventBridge Scheduler uses a randomly generated token for the request to ensure idempotency.
    /// </summary>
    public string? ClientToken { get; init; }
}
