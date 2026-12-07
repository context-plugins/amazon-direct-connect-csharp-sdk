using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect.Models;

public record DeleteDirectConnectGatewayAssociationProposalRequest
{
    /// <summary>
    /// The ID of the proposal.
    /// </summary>
    [JsonPropertyName("proposalId")]
    public required string ProposalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
