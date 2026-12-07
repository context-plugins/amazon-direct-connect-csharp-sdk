using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DisassociateConnectionFromLag operation.
/// </summary>
public sealed record DisassociateConnectionFromLagOperationRequest
{
    public required XAmzTargetDisassociateConnectionFromLag XAmzTarget { get; init; }
}
