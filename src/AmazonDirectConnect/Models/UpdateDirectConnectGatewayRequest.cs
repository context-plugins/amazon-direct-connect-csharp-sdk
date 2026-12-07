using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record UpdateDirectConnectGatewayRequest
{
    /// <summary>
    /// The ID of the Direct Connect gateway to update.
    /// </summary>
    [JsonPropertyName("directConnectGatewayId")]
    public required string DirectConnectGatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name for the Direct Connect gateway.
    /// </summary>
    [JsonPropertyName("newDirectConnectGatewayName")]
    public required string NewDirectConnectGatewayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
