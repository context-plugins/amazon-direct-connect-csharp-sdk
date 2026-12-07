using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record UpdateConnectionsBillingModeRequest
{
    /// <summary>
    /// The IDs of the connections to update. You can specify from 1 to 200 connections.
    /// </summary>
    [JsonPropertyName("connectionIds")]
    public required IReadOnlyList<string> ConnectionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The billing mode to apply to the specified connections. The valid values are PayAsYouGo, FlatRateTier1, FlatRateTier2, FlatRateTier3, FlatRateTier4, and FlatRateTier5.
    /// </summary>
    [JsonPropertyName("billingMode")]
    public required BillingModeUpdateConnectionsBillingModeRequest BillingMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateConnectionsBillingModeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionIds.ValueEquals(other.ConnectionIds)
            && BillingMode.ValueEquals(other.BillingMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionIds);
        hash.AddValue(BillingMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
