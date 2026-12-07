using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateConnectionsBillingMode operation.
/// </summary>
public sealed record UpdateConnectionsBillingModeOperationRequest
{
    public required XAmzTargetUpdateConnectionsBillingMode XAmzTarget { get; init; }
}
