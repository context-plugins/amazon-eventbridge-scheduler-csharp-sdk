namespace AmazonEventbridgeScheduler.Requests.ScheduleGroups;

/// <summary>
/// The inputs of the DeleteScheduleGroup operation.
/// </summary>
public sealed record DeleteScheduleGroupRequest
{
    /// <summary>
    /// The name of the schedule group to delete.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier you provide to ensure the idempotency of the request. If you do not specify a client token, EventBridge Scheduler uses a randomly generated token for the request to ensure idempotency.
    /// </summary>
    public string? ClientToken { get; init; }
}
