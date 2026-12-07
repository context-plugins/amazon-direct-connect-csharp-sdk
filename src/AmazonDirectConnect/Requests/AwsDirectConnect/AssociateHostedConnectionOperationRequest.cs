using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AssociateHostedConnection operation.
/// </summary>
public sealed record AssociateHostedConnectionOperationRequest
{
    public required XAmzTargetAssociateHostedConnection XAmzTarget { get; init; }
}
