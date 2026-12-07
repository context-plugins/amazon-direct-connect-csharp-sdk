using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmCustomerAgreement2 operation.
/// </summary>
public sealed record ConfirmCustomerAgreement2Request
{
    public required XAmzTargetConfirmCustomerAgreement XAmzTarget { get; init; }
}
