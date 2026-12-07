using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record AllocateTransitVirtualInterfaceRequest
{
    /// <summary>
    /// The ID of the connection on which the transit virtual interface is provisioned.
    /// </summary>
    [JsonPropertyName("connectionId")]
    public required string ConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the transit virtual interface.
    /// </summary>
    [JsonPropertyName("ownerAccount")]
    public required string OwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("newTransitVirtualInterfaceAllocation")]
    public required NewTransitVirtualInterfaceAllocation NewTransitVirtualInterfaceAllocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
