using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateVirtualInterface>))]
public sealed class XAmzTargetAssociateVirtualInterface : OpenStringEnum<XAmzTargetAssociateVirtualInterface>
{
    private XAmzTargetAssociateVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateVirtualInterface OvertureServiceAssociateVirtualInterface = new(
        "OvertureService.AssociateVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAssociateVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceAssociateVirtualInterface => onOvertureServiceAssociateVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAssociateVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceAssociateVirtualInterface) onOvertureServiceAssociateVirtualInterface();
        else otherwise(Value);
    }
}
