using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record AllocatePrivateVirtualInterfaceRequest
{
    /// <summary>
    /// The ID of the connection on which the private virtual interface is provisioned.
    /// </summary>
    [JsonPropertyName("connectionId")]
    public required string ConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the virtual private interface.
    /// </summary>
    [JsonPropertyName("ownerAccount")]
    public required string OwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("newPrivateVirtualInterfaceAllocation")]
    public required NewPrivateVirtualInterfaceAllocation NewPrivateVirtualInterfaceAllocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
