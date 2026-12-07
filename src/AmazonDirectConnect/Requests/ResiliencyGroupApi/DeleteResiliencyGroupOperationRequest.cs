using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.ResiliencyGroupApi;

/// <summary>
/// The inputs of the DeleteResiliencyGroup operation.
/// </summary>
public sealed record DeleteResiliencyGroupOperationRequest
{
    public required XAmzTargetDeleteResiliencyGroup XAmzTarget { get; init; }
}
