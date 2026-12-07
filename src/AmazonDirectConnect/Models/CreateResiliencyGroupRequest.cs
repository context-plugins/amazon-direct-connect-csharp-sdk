using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record CreateResiliencyGroupRequest
{
    /// <summary>
    /// The name of the resiliency group.
    /// </summary>
    [JsonPropertyName("resiliencyGroupName")]
    public required string ResiliencyGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resiliency model that the resiliency group is intended to meet. The valid values are maximum-resiliency, high-resiliency, and basic-resiliency.
    /// </summary>
    [JsonPropertyName("intendedResiliencyModel")]
    public required IntendedResiliencyModel IntendedResiliencyModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The tags to associate with the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateResiliencyGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResiliencyGroupName.ValueEquals(other.ResiliencyGroupName)
            && IntendedResiliencyModel.ValueEquals(other.IntendedResiliencyModel)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResiliencyGroupName);
        hash.AddValue(IntendedResiliencyModel);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
