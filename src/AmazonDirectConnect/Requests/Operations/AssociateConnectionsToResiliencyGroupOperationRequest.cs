using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateConnectionsToResiliencyGroup operation.
/// </summary>
public sealed record AssociateConnectionsToResiliencyGroupOperationRequest
{
    public required XAmzTargetAssociateConnectionsToResiliencyGroup XAmzTarget { get; init; }
}
