using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the StopBgpFailoverTest operation.
/// </summary>
public sealed record StopBgpFailoverTestOperationRequest
{
    public required XAmzTargetStopBgpFailoverTest XAmzTarget { get; init; }
}
