using System;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record EventBridgeParameters
{
    /// <summary>
    /// A free-form string, with a maximum of 128 characters, used to decide what fields to expect in the event detail.
    /// </summary>
    [JsonPropertyName("DetailType")]
    public required string DetailType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source of the event.
    /// </summary>
    [JsonPropertyName("Source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
