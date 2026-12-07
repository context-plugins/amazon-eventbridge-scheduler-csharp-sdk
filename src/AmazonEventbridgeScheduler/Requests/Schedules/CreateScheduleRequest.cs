using AmazonEventbridgeScheduler.Models;

namespace AmazonEventbridgeScheduler.Requests.Schedules;

/// <summary>
/// The inputs of the CreateSchedule operation.
/// </summary>
public sealed record CreateScheduleRequest
{
    /// <summary>
    /// The name of the schedule that you are creating.
    /// </summary>
    public required string Name { get; init; }

    public SchedulesRequest? Body { get; init; }
}
