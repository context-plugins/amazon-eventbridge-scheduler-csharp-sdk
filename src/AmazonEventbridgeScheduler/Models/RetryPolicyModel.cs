using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record RetryPolicyModel
{
    /// <summary>
    /// The maximum amount of time, in seconds, to continue to make retry attempts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumEventAgeInSeconds")]
    public int? MaximumEventAgeInSeconds { get; init; }

    /// <summary>
    /// The maximum number of retry attempts to make before the request fails. Retry attempts with exponential backoff continue until either the maximum number of attempts is made or until the duration of the MaximumEventAgeInSeconds is reached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumRetryAttempts")]
    public int? MaximumRetryAttempts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
