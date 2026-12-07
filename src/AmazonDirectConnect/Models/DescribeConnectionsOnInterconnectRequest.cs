using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record DescribeConnectionsOnInterconnectRequest
{
    /// <summary>
    /// The ID of the interconnect.
    /// </summary>
    [JsonPropertyName("interconnectId")]
    public required string InterconnectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
