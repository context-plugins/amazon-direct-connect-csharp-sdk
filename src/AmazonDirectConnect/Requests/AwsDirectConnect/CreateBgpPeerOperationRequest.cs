using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateBgpPeer operation.
/// </summary>
public sealed record CreateBgpPeerOperationRequest
{
    public required XAmzTargetCreateBgpPeer XAmzTarget { get; init; }
}
