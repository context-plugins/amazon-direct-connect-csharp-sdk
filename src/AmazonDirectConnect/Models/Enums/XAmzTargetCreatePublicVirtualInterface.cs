using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePublicVirtualInterface>))]
public sealed class XAmzTargetCreatePublicVirtualInterface : OpenStringEnum<XAmzTargetCreatePublicVirtualInterface>
{
    private XAmzTargetCreatePublicVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePublicVirtualInterface OvertureServiceCreatePublicVirtualInterface = new(
        "OvertureService.CreatePublicVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreatePublicVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceCreatePublicVirtualInterface => onOvertureServiceCreatePublicVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreatePublicVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceCreatePublicVirtualInterface) onOvertureServiceCreatePublicVirtualInterface();
        else otherwise(Value);
    }
}
