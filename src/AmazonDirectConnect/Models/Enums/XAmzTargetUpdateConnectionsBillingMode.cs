using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateConnectionsBillingMode>))]
public sealed class XAmzTargetUpdateConnectionsBillingMode : OpenStringEnum<XAmzTargetUpdateConnectionsBillingMode>
{
    private XAmzTargetUpdateConnectionsBillingMode(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateConnectionsBillingMode OvertureServiceUpdateConnectionsBillingMode = new(
        "OvertureService.UpdateConnectionsBillingMode");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateConnectionsBillingMode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceUpdateConnectionsBillingMode => onOvertureServiceUpdateConnectionsBillingMode(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateConnectionsBillingMode, Action<string> otherwise)
    {
        if (this == OvertureServiceUpdateConnectionsBillingMode) onOvertureServiceUpdateConnectionsBillingMode();
        else otherwise(Value);
    }
}
