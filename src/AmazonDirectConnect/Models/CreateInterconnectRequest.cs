using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record CreateInterconnectRequest
{
    /// <summary>
    /// The name of the interconnect.
    /// </summary>
    [JsonPropertyName("interconnectName")]
    public required string InterconnectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port bandwidth, in Gbps. The possible values are 1, 10, and 100.
    /// </summary>
    [JsonPropertyName("bandwidth")]
    public required string Bandwidth
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The location of the interconnect.
    /// </summary>
    [JsonPropertyName("location")]
    public required string Location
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
    /// The tags to associate with the interconnect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The name of the service provider associated with the interconnect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerName")]
    public string? ProviderName { get; init; }

    /// <summary>
    /// Indicates whether you want the interconnect to support MAC Security (MACsec).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestMACSec")]
    public bool? RequestMacSec { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateInterconnectRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InterconnectName.ValueEquals(other.InterconnectName)
            && Bandwidth.ValueEquals(other.Bandwidth)
            && Location.ValueEquals(other.Location)
            && LagId.ValueEquals(other.LagId)
            && Tags.ValueEquals(other.Tags)
            && ProviderName.ValueEquals(other.ProviderName)
            && RequestMacSec.ValueEquals(other.RequestMacSec)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InterconnectName);
        hash.AddValue(Bandwidth);
        hash.AddValue(Location);
        hash.AddValue(LagId);
        hash.AddValue(Tags);
        hash.AddValue(ProviderName);
        hash.AddValue(RequestMacSec);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
