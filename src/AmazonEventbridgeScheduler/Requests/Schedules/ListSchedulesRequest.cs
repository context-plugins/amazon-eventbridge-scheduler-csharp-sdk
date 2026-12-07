namespace AmazonEventbridgeScheduler.Requests.Schedules;

/// <summary>
/// The inputs of the ListSchedules operation.
/// </summary>
public sealed record ListSchedulesRequest
{
    /// <summary>
    /// If specified, only lists the schedules whose associated schedule group matches the given filter.
    /// </summary>
    public string? ScheduleGroup { get; init; }

    /// <summary>
    /// Schedule name prefix to return the filtered list of resources.
    /// </summary>
    public string? NamePrefix { get; init; }

    /// <summary>
    /// If specified, only lists the schedules whose current state matches the given filter.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// The token returned by a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// If specified, limits the number of results returned by this operation. The operation also returns a NextToken which you can use in a subsequent operation to retrieve the next set of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
