using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmTransitVirtualInterface>))]
public sealed class XAmzTargetConfirmTransitVirtualInterface : OpenStringEnum<XAmzTargetConfirmTransitVirtualInterface>
{
    private XAmzTargetConfirmTransitVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmTransitVirtualInterface OvertureServiceConfirmTransitVirtualInterface = new(
        "OvertureService.ConfirmTransitVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceConfirmTransitVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceConfirmTransitVirtualInterface => onOvertureServiceConfirmTransitVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceConfirmTransitVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceConfirmTransitVirtualInterface) onOvertureServiceConfirmTransitVirtualInterface();
        else otherwise(Value);
    }
}
