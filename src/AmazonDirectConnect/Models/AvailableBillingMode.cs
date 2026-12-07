using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record AvailableBillingMode
{
    /// <summary>
    /// The billing mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingMode")]
    public BillingMode? BillingMode { get; init; }

    /// <summary>
    /// The port speeds available for the billing mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availablePortSpeeds")]
    public IReadOnlyList<string>? AvailablePortSpeeds { get; init; }

    /// <summary>
    /// The Amazon Web Services Regions included with the billing mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includedRegions")]
    public IReadOnlyList<string>? IncludedRegions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AvailableBillingMode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BillingMode.ValueEquals(other.BillingMode)
            && AvailablePortSpeeds.ValueEquals(other.AvailablePortSpeeds)
            && IncludedRegions.ValueEquals(other.IncludedRegions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BillingMode);
        hash.AddValue(AvailablePortSpeeds);
        hash.AddValue(IncludedRegions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
