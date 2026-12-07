using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Extensions;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record ListScheduleGroupsOutput
{
    /// <summary>
    /// Indicates whether there are additional results to retrieve. If the value is null, there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The schedule groups that match the specified criteria.
    /// </summary>
    [JsonPropertyName("ScheduleGroups")]
    public required IReadOnlyList<ScheduleGroupSummary> ScheduleGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListScheduleGroupsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && ScheduleGroups.ValueEquals(other.ScheduleGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(ScheduleGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
