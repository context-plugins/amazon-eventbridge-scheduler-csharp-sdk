using System.Collections.Generic;

namespace AmazonEventbridgeScheduler.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the schedule group from which you are removing tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The list of tag keys to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
