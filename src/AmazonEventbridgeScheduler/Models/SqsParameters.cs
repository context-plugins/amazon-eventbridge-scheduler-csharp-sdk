using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record SqsParameters
{
    /// <summary>
    /// The FIFO message group ID to use as the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageGroupId")]
    public string? MessageGroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
