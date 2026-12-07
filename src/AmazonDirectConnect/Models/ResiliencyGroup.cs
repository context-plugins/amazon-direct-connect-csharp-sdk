using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record ResiliencyGroup
{
    /// <summary>
    /// The ID of the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resiliencyGroupId")]
    public string? ResiliencyGroupId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resiliencyGroupArn")]
    public string? ResiliencyGroupArn { get; init; }

    /// <summary>
    /// The name of the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resiliencyGroupName")]
    public string? ResiliencyGroupName { get; init; }

    /// <summary>
    /// The type of the resiliency group. The valid value is Managed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resiliencyGroupType")]
    public ResiliencyGroupType? ResiliencyGroupType { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerAccount")]
    public string? OwnerAccount { get; init; }

    /// <summary>
    /// The state of the resiliency group. The valid values are pending, available, deleting, and deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateAwsDirectConnectResiliencyGroupApi? State { get; init; }

    /// <summary>
    /// The tags associated with the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResiliencyGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResiliencyGroupId.ValueEquals(other.ResiliencyGroupId)
            && ResiliencyGroupArn.ValueEquals(other.ResiliencyGroupArn)
            && ResiliencyGroupName.ValueEquals(other.ResiliencyGroupName)
            && ResiliencyGroupType.ValueEquals(other.ResiliencyGroupType)
            && OwnerAccount.ValueEquals(other.OwnerAccount)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResiliencyGroupId);
        hash.AddValue(ResiliencyGroupArn);
        hash.AddValue(ResiliencyGroupName);
        hash.AddValue(ResiliencyGroupType);
        hash.AddValue(OwnerAccount);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
