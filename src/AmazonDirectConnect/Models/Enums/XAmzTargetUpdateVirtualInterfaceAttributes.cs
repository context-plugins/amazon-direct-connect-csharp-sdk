using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateVirtualInterfaceAttributes>))]
public sealed class XAmzTargetUpdateVirtualInterfaceAttributes : OpenStringEnum<XAmzTargetUpdateVirtualInterfaceAttributes>
{
    private XAmzTargetUpdateVirtualInterfaceAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateVirtualInterfaceAttributes OvertureServiceUpdateVirtualInterfaceAttributes = new(
        "OvertureService.UpdateVirtualInterfaceAttributes");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateVirtualInterfaceAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceUpdateVirtualInterfaceAttributes => onOvertureServiceUpdateVirtualInterfaceAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateVirtualInterfaceAttributes, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceUpdateVirtualInterfaceAttributes) onOvertureServiceUpdateVirtualInterfaceAttributes();
        else otherwise(Value);
    }
}
