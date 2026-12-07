using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AssociateConnectionWithLag operation.
/// </summary>
public sealed record AssociateConnectionWithLagOperationRequest
{
    public required XAmzTargetAssociateConnectionWithLag XAmzTarget { get; init; }
}
