using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteVirtualInterface>))]
public sealed class XAmzTargetDeleteVirtualInterface : OpenStringEnum<XAmzTargetDeleteVirtualInterface>
{
    private XAmzTargetDeleteVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteVirtualInterface OvertureServiceDeleteVirtualInterface = new(
        "OvertureService.DeleteVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteVirtualInterface => onOvertureServiceDeleteVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteVirtualInterface) onOvertureServiceDeleteVirtualInterface();
        else otherwise(Value);
    }
}
