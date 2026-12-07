using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.ResiliencyGroupApi;

/// <summary>
/// The inputs of the UpdateResiliencyGroup operation.
/// </summary>
public sealed record UpdateResiliencyGroupOperationRequest
{
    public required XAmzTargetUpdateResiliencyGroup XAmzTarget { get; init; }
}
