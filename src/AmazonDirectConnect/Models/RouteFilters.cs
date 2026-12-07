using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Extensions;
using AmazonDirectConnect.Core.Models;
using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Models;

public record RouteFilters
{
    /// <summary>
    /// The direction of the routes to return. The valid values are accepted (routes received from the customer network) and advertised (routes advertised to the customer network).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("routeDirection")]
    public RouteDirection? RouteDirection { get; init; }

    /// <summary>
    /// The address family of the routes to return. The valid values are ipv4 and ipv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressFamily")]
    public AddressFamilyRouteFilters? AddressFamily { get; init; }

    /// <summary>
    /// The CIDRs (prefixes) used to filter the routes. You can specify up to 10 CIDRs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cidrs")]
    public IReadOnlyList<string>? Cidrs { get; init; }

    /// <summary>
    /// The autonomous system (AS) numbers used to filter the routes by their AS path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("asPath")]
    public IReadOnlyList<int>? AsPath { get; init; }

    /// <summary>
    /// The BGP communities used to filter the routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("communities")]
    public IReadOnlyList<string>? Communities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteDirection.ValueEquals(other.RouteDirection)
            && AddressFamily.ValueEquals(other.AddressFamily)
            && Cidrs.ValueEquals(other.Cidrs)
            && AsPath.ValueEquals(other.AsPath)
            && Communities.ValueEquals(other.Communities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteDirection);
        hash.AddValue(AddressFamily);
        hash.AddValue(Cidrs);
        hash.AddValue(AsPath);
        hash.AddValue(Communities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
