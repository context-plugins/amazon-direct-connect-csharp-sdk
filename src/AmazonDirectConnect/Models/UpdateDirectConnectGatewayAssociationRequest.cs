using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record UpdateDirectConnectGatewayAssociationRequest
{
    /// <summary>
    /// The ID of the Direct Connect gateway association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associationId")]
    public string? AssociationId { get; init; }

    /// <summary>
    /// The Amazon VPC prefixes to advertise to the Direct Connect gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addAllowedPrefixesToDirectConnectGateway")]
    public IReadOnlyList<RouteFilterPrefix>? AddAllowedPrefixesToDirectConnectGateway { get; init; }

    /// <summary>
    /// The Amazon VPC prefixes to no longer advertise to the Direct Connect gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeAllowedPrefixesToDirectConnectGateway")]
    public IReadOnlyList<RouteFilterPrefix>? RemoveAllowedPrefixesToDirectConnectGateway { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDirectConnectGatewayAssociationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociationId.ValueEquals(other.AssociationId)
            && AddAllowedPrefixesToDirectConnectGateway.ValueEquals(other.AddAllowedPrefixesToDirectConnectGateway)
            && RemoveAllowedPrefixesToDirectConnectGateway.ValueEquals(
                other.RemoveAllowedPrefixesToDirectConnectGateway)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociationId);
        hash.AddValue(AddAllowedPrefixesToDirectConnectGateway);
        hash.AddValue(RemoveAllowedPrefixesToDirectConnectGateway);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
