namespace AmazonEventbridgeScheduler.Requests.ScheduleGroups;

/// <summary>
/// The inputs of the ListScheduleGroups operation.
/// </summary>
public sealed record ListScheduleGroupsRequest
{
    /// <summary>
    /// The name prefix that you can use to return a filtered list of your schedule groups.
    /// </summary>
    public string? NamePrefix { get; init; }

    /// <summary>
    /// The token returned by a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// If specified, limits the number of results returned by this operation. The operation also returns a NextToken which you can use in a subsequent operation to retrieve the next set of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
