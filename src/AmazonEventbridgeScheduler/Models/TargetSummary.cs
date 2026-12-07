using System;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record TargetSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the target.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
