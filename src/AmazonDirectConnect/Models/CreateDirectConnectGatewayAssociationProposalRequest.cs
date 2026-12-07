using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record CreateDirectConnectGatewayAssociationProposalRequest
{
    /// <summary>
    /// The ID of the Direct Connect gateway.
    /// </summary>
    [JsonPropertyName("directConnectGatewayId")]
    public required string DirectConnectGatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the Direct Connect gateway.
    /// </summary>
    [JsonPropertyName("directConnectGatewayOwnerAccount")]
    public required string DirectConnectGatewayOwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the virtual private gateway or transit gateway.
    /// </summary>
    [JsonPropertyName("gatewayId")]
    public required string GatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(CreateDirectConnectGatewayAssociationProposalRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectConnectGatewayId.ValueEquals(other.DirectConnectGatewayId)
            && DirectConnectGatewayOwnerAccount.ValueEquals(other.DirectConnectGatewayOwnerAccount)
            && GatewayId.ValueEquals(other.GatewayId)
            && AddAllowedPrefixesToDirectConnectGateway.ValueEquals(other.AddAllowedPrefixesToDirectConnectGateway)
            && RemoveAllowedPrefixesToDirectConnectGateway.ValueEquals(
                other.RemoveAllowedPrefixesToDirectConnectGateway)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectConnectGatewayId);
        hash.AddValue(DirectConnectGatewayOwnerAccount);
        hash.AddValue(GatewayId);
        hash.AddValue(AddAllowedPrefixesToDirectConnectGateway);
        hash.AddValue(RemoveAllowedPrefixesToDirectConnectGateway);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
