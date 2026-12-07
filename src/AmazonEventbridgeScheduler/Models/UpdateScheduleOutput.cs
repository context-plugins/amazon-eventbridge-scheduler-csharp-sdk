using System;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record UpdateScheduleOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the schedule that you updated.
    /// </summary>
    [JsonPropertyName("ScheduleArn")]
    public required string ScheduleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
