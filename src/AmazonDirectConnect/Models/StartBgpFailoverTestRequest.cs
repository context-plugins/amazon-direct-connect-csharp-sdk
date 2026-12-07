using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record StartBgpFailoverTestRequest
{
    /// <summary>
    /// The ID of the virtual interface you want to test.
    /// </summary>
    [JsonPropertyName("virtualInterfaceId")]
    public required string VirtualInterfaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The BGP peers to place in the DOWN state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bgpPeers")]
    public IReadOnlyList<string>? BgpPeers { get; init; }

    /// <summary>
    /// The time in minutes that the virtual interface failover test will last. Maximum value: 4,320 minutes (72 hours). Default: 180 minutes (3 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testDurationInMinutes")]
    public int? TestDurationInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartBgpFailoverTestRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VirtualInterfaceId.ValueEquals(other.VirtualInterfaceId)
            && BgpPeers.ValueEquals(other.BgpPeers)
            && TestDurationInMinutes.ValueEquals(other.TestDurationInMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VirtualInterfaceId);
        hash.AddValue(BgpPeers);
        hash.AddValue(TestDurationInMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
