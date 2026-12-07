using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record UpdateConnectionsBillingModeResponse
{
    /// <summary>
    /// The billing mode applied to the connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingMode")]
    public BillingModeUpdateConnectionsBillingModeResponse? BillingMode { get; init; }

    /// <summary>
    /// The connections with the updated billing mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connections")]
    public IReadOnlyList<Connection>? Connections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateConnectionsBillingModeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BillingMode.ValueEquals(other.BillingMode)
            && Connections.ValueEquals(other.Connections)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BillingMode);
        hash.AddValue(Connections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
