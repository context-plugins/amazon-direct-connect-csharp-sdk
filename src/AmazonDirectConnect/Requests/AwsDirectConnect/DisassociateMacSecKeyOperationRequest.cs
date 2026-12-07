using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DisassociateMacSecKey operation.
/// </summary>
public sealed record DisassociateMacSecKeyOperationRequest
{
    public required XAmzTargetDisassociateMacSecKey XAmzTarget { get; init; }
}
