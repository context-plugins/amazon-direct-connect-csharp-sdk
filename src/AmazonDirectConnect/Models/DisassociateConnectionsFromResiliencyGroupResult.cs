using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record DisassociateConnectionsFromResiliencyGroupResult
{
    /// <summary>
    /// The connection associations for the resiliency group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resiliencyGroupAssociations")]
    public IReadOnlyList<ResiliencyGroupAssociation>? ResiliencyGroupAssociations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisassociateConnectionsFromResiliencyGroupResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResiliencyGroupAssociations.ValueEquals(other.ResiliencyGroupAssociations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResiliencyGroupAssociations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
