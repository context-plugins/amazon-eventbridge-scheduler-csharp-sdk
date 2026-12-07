using AmazonEventbridgeScheduler.Models;

namespace AmazonEventbridgeScheduler.Requests.Schedules;

/// <summary>
/// The inputs of the UpdateSchedule operation.
/// </summary>
public sealed record UpdateScheduleRequest
{
    /// <summary>
    /// The name of the schedule that you are updating.
    /// </summary>
    public required string Name { get; init; }

    public SchedulesRequestUpdateSchedule? Body { get; init; }
}
