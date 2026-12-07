using System;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record FlexibleTimeWindow
{
    /// <summary>
    /// Determines whether the schedule is invoked within a flexible time window.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required string Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum time window during which a schedule can be invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumWindowInMinutes")]
    public int? MaximumWindowInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
