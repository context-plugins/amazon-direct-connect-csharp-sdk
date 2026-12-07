using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record Location
{
    /// <summary>
    /// The code for the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationCode")]
    public string? LocationCode { get; init; }

    /// <summary>
    /// The name of the location. This includes the name of the colocation partner and the physical site of the building.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationName")]
    public string? LocationName { get; init; }

    /// <summary>
    /// The Amazon Web Services Region for the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// The available port speeds for the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availablePortSpeeds")]
    public IReadOnlyList<string>? AvailablePortSpeeds { get; init; }

    /// <summary>
    /// The name of the service provider for the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableProviders")]
    public IReadOnlyList<string>? AvailableProviders { get; init; }

    /// <summary>
    /// The available MAC Security (MACsec) port speeds for the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableMacSecPortSpeeds")]
    public IReadOnlyList<string>? AvailableMacSecPortSpeeds { get; init; }

    /// <summary>
    /// The billing modes available at the location, including the port speeds and Amazon Web Services Regions supported by each mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableBillingModes")]
    public IReadOnlyList<AvailableBillingMode>? AvailableBillingModes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Location? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationCode.ValueEquals(other.LocationCode)
            && LocationName.ValueEquals(other.LocationName)
            && Region.ValueEquals(other.Region)
            && AvailablePortSpeeds.ValueEquals(other.AvailablePortSpeeds)
            && AvailableProviders.ValueEquals(other.AvailableProviders)
            && AvailableMacSecPortSpeeds.ValueEquals(other.AvailableMacSecPortSpeeds)
            && AvailableBillingModes.ValueEquals(other.AvailableBillingModes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationCode);
        hash.AddValue(LocationName);
        hash.AddValue(Region);
        hash.AddValue(AvailablePortSpeeds);
        hash.AddValue(AvailableProviders);
        hash.AddValue(AvailableMacSecPortSpeeds);
        hash.AddValue(AvailableBillingModes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
