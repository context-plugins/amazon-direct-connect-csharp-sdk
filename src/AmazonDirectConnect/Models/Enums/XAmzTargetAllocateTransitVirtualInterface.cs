using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAllocateTransitVirtualInterface>))]
public sealed class XAmzTargetAllocateTransitVirtualInterface : OpenStringEnum<XAmzTargetAllocateTransitVirtualInterface>
{
    private XAmzTargetAllocateTransitVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAllocateTransitVirtualInterface OvertureServiceAllocateTransitVirtualInterface = new(
        "OvertureService.AllocateTransitVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAllocateTransitVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceAllocateTransitVirtualInterface => onOvertureServiceAllocateTransitVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAllocateTransitVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceAllocateTransitVirtualInterface) onOvertureServiceAllocateTransitVirtualInterface();
        else otherwise(Value);
    }
}
