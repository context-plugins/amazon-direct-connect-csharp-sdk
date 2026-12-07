using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record AssociateHostedConnectionRequest
{
    /// <summary>
    /// The ID of the hosted connection.
    /// </summary>
    [JsonPropertyName("connectionId")]
    public required string ConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the interconnect or the LAG.
    /// </summary>
    [JsonPropertyName("parentConnectionId")]
    public required string ParentConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
