using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.ResiliencyGroupApi;

/// <summary>
/// The inputs of the GetResiliencyGroup operation.
/// </summary>
public sealed record GetResiliencyGroupOperationRequest
{
    public required XAmzTargetGetResiliencyGroup XAmzTarget { get; init; }
}
