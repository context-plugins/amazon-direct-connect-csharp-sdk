using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.ResiliencyGroupApi;

/// <summary>
/// The inputs of the CreateResiliencyGroup operation.
/// </summary>
public sealed record CreateResiliencyGroupOperationRequest
{
    public required XAmzTargetAwsDirectConnectResiliencyGroupApi XAmzTarget { get; init; }
}
