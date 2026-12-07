using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateTransitVirtualInterface>))]
public sealed class XAmzTargetCreateTransitVirtualInterface : OpenStringEnum<XAmzTargetCreateTransitVirtualInterface>
{
    private XAmzTargetCreateTransitVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateTransitVirtualInterface OvertureServiceCreateTransitVirtualInterface = new(
        "OvertureService.CreateTransitVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateTransitVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceCreateTransitVirtualInterface => onOvertureServiceCreateTransitVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateTransitVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceCreateTransitVirtualInterface) onOvertureServiceCreateTransitVirtualInterface();
        else otherwise(Value);
    }
}
