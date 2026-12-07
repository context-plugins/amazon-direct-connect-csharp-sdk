using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record CreateTransitVirtualInterfaceRequest
{
    /// <summary>
    /// The ID of the connection.
    /// </summary>
    [JsonPropertyName("connectionId")]
    public required string ConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("newTransitVirtualInterface")]
    public required NewTransitVirtualInterface NewTransitVirtualInterface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
