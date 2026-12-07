using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record DescribeDirectConnectGatewaysResult
{
    /// <summary>
    /// The Direct Connect gateways.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directConnectGateways")]
    public IReadOnlyList<DirectConnectGateway>? DirectConnectGateways { get; init; }

    /// <summary>
    /// The token to retrieve the next page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDirectConnectGatewaysResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectConnectGateways.ValueEquals(other.DirectConnectGateways)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectConnectGateways);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
