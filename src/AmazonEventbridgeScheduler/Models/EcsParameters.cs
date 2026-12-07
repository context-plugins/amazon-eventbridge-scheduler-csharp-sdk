using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridgeScheduler.Core.Extensions;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Models;

public record EcsParameters
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the task definition to use if the event target is an Amazon ECS task.
    /// </summary>
    [JsonPropertyName("TaskDefinitionArn")]
    public required string TaskDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of tasks to create based on TaskDefinition. The default is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskCount")]
    public int? TaskCount { get; init; }

    /// <summary>
    /// Specifies the launch type on which your task is running. The launch type that you specify here must match one of the launch type (compatibilities) of the target task. The FARGATE value is supported only in the Regions where Fargate with Amazon ECS is supported. For more information, see AWS Fargate on Amazon ECS in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchType")]
    public string? LaunchType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// Specifies the platform version for the task. Specify only the numeric portion of the platform version, such as 1.1.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlatformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// Specifies an ECS task group for the task. The maximum length is 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Group")]
    public string? Group { get; init; }

    /// <summary>
    /// The capacity provider strategy to use for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? CapacityProviderStrategy { get; init; }

    /// <summary>
    /// Specifies whether to enable Amazon ECS managed tags for the task. For more information, see Tagging Your Amazon ECS Resources in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// Whether or not to enable the execute command functionality for the containers in this task. If true, this enables execute command functionality on all containers in the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// An array of placement constraint objects to use for the task. You can specify up to 10 constraints per task (including constraints in the task definition and those specified at runtime).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementConstraints")]
    public IReadOnlyList<PlacementConstraint>? PlacementConstraints { get; init; }

    /// <summary>
    /// The task placement strategy for a task or service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementStrategy")]
    public IReadOnlyList<PlacementStrategy>? PlacementStrategy { get; init; }

    /// <summary>
    /// Specifies whether to propagate the tags from the task definition to the task. If no value is specified, the tags are not propagated. Tags can only be propagated to the task during task creation. To add tags to a task after task creation, use Amazon ECS's TagResource API action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropagateTags")]
    public string? PropagateTags { get; init; }

    /// <summary>
    /// The reference ID to use for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceId")]
    public string? ReferenceId { get; init; }

    /// <summary>
    /// The metadata that you apply to the task to help you categorize and organize them. Each tag consists of a key and an optional value, both of which you define. For more information, see RunTask in the Amazon ECS API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskDefinitionArn.ValueEquals(other.TaskDefinitionArn)
            && TaskCount.ValueEquals(other.TaskCount)
            && LaunchType.ValueEquals(other.LaunchType)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && Group.ValueEquals(other.Group)
            && CapacityProviderStrategy.ValueEquals(other.CapacityProviderStrategy)
            && EnableEcsManagedTags.ValueEquals(other.EnableEcsManagedTags)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && PlacementConstraints.ValueEquals(other.PlacementConstraints)
            && PlacementStrategy.ValueEquals(other.PlacementStrategy)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && ReferenceId.ValueEquals(other.ReferenceId)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskDefinitionArn);
        hash.AddValue(TaskCount);
        hash.AddValue(LaunchType);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(PlatformVersion);
        hash.AddValue(Group);
        hash.AddValue(CapacityProviderStrategy);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(PlacementConstraints);
        hash.AddValue(PlacementStrategy);
        hash.AddValue(PropagateTags);
        hash.AddValue(ReferenceId);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
