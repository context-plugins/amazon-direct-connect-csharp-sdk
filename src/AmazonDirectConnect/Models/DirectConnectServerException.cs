using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record DirectConnectServerException
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
