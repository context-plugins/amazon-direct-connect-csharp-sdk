using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record DeleteResiliencyGroupRequest
{
    /// <summary>
    /// The ID of the resiliency group.
    /// </summary>
    [JsonPropertyName("resiliencyGroupId")]
    public required string ResiliencyGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
