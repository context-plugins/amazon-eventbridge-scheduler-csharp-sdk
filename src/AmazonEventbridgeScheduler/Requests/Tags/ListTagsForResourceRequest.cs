namespace AmazonEventbridgeScheduler.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the EventBridge Scheduler resource for which you want to view tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
