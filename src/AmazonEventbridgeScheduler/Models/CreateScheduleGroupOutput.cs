using System;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record CreateScheduleGroupOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the schedule group.
    /// </summary>
    [JsonPropertyName("ScheduleGroupArn")]
    public required string ScheduleGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
