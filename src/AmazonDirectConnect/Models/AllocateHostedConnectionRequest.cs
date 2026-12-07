using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record AllocateHostedConnectionRequest
{
    /// <summary>
    /// The ID of the interconnect or LAG.
    /// </summary>
    [JsonPropertyName("connectionId")]
    public required string ConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account ID of the customer for the connection.
    /// </summary>
    [JsonPropertyName("ownerAccount")]
    public required string OwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bandwidth of the connection. The possible values are 50Mbps, 100Mbps, 200Mbps, 300Mbps, 400Mbps, 500Mbps, 1Gbps, 2Gbps, 5Gbps, 10Gbps, and 25Gbps. Note that only those Direct Connect Partners who have met specific requirements are allowed to create a 1Gbps, 2Gbps, 5Gbps, 10Gbps, or 25Gbps hosted connection.
    /// </summary>
    [JsonPropertyName("bandwidth")]
    public required string Bandwidth
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the hosted connection.
    /// </summary>
    [JsonPropertyName("connectionName")]
    public required string ConnectionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The dedicated VLAN provisioned to the hosted connection.
    /// </summary>
    [JsonPropertyName("vlan")]
    public required int Vlan { get; init; }

    /// <summary>
    /// The tags associated with the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AllocateHostedConnectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionId.ValueEquals(other.ConnectionId)
            && OwnerAccount.ValueEquals(other.OwnerAccount)
            && Bandwidth.ValueEquals(other.Bandwidth)
            && ConnectionName.ValueEquals(other.ConnectionName)
            && Vlan.ValueEquals(other.Vlan)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionId);
        hash.AddValue(OwnerAccount);
        hash.AddValue(Bandwidth);
        hash.AddValue(ConnectionName);
        hash.AddValue(Vlan);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
