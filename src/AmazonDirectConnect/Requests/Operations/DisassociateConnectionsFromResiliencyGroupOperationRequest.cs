using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateConnectionsFromResiliencyGroup operation.
/// </summary>
public sealed record DisassociateConnectionsFromResiliencyGroupOperationRequest
{
    public required XAmzTargetDisassociateConnectionsFromResiliencyGroup XAmzTarget { get; init; }
}
