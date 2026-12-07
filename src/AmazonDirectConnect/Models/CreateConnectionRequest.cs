using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record CreateConnectionRequest
{
    /// <summary>
    /// The location of the connection.
    /// </summary>
    [JsonPropertyName("location")]
    public required string Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bandwidth of the connection.
    /// </summary>
    [JsonPropertyName("bandwidth")]
    public required string Bandwidth
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the connection.
    /// </summary>
    [JsonPropertyName("connectionName")]
    public required string ConnectionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lagId")]
    public string? LagId { get; init; }

    /// <summary>
    /// The tags to associate with the lag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The name of the service provider associated with the requested connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerName")]
    public string? ProviderName { get; init; }

    /// <summary>
    /// Indicates whether you want the connection to support MAC Security (MACsec). MAC Security (MACsec) is unavailable on hosted connections. For information about MAC Security (MACsec) prerequisites, see MAC Security in Direct Connect in the Direct Connect User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestMACSec")]
    public bool? RequestMacSec { get; init; }

    /// <summary>
    /// The billing mode for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingMode")]
    public BillingModeCreateConnectionRequest? BillingMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateConnectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Location.ValueEquals(other.Location)
            && Bandwidth.ValueEquals(other.Bandwidth)
            && ConnectionName.ValueEquals(other.ConnectionName)
            && LagId.ValueEquals(other.LagId)
            && Tags.ValueEquals(other.Tags)
            && ProviderName.ValueEquals(other.ProviderName)
            && RequestMacSec.ValueEquals(other.RequestMacSec)
            && BillingMode.ValueEquals(other.BillingMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Location);
        hash.AddValue(Bandwidth);
        hash.AddValue(ConnectionName);
        hash.AddValue(LagId);
        hash.AddValue(Tags);
        hash.AddValue(ProviderName);
        hash.AddValue(RequestMacSec);
        hash.AddValue(BillingMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
