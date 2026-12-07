using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteBgpPeer operation.
/// </summary>
public sealed record DeleteBgpPeerOperationRequest
{
    public required XAmzTargetDeleteBgpPeer XAmzTarget { get; init; }
}
