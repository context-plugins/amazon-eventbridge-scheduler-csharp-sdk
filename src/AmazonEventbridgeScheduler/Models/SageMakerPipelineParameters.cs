using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Extensions;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record SageMakerPipelineParameters
{
    /// <summary>
    /// List of parameter names and values to use when executing the SageMaker Model Building Pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineParameterList")]
    public IReadOnlyList<SageMakerPipelineParameter>? PipelineParameterList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SageMakerPipelineParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineParameterList.ValueEquals(other.PipelineParameterList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineParameterList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
