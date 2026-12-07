using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListVirtualInterfaceRoutes>))]
public sealed class XAmzTargetListVirtualInterfaceRoutes : OpenStringEnum<XAmzTargetListVirtualInterfaceRoutes>
{
    private XAmzTargetListVirtualInterfaceRoutes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListVirtualInterfaceRoutes OvertureServiceListVirtualInterfaceRoutes = new(
        "OvertureService.ListVirtualInterfaceRoutes");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceListVirtualInterfaceRoutes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceListVirtualInterfaceRoutes => onOvertureServiceListVirtualInterfaceRoutes(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceListVirtualInterfaceRoutes, Action<string> otherwise)
    {
        if (this == OvertureServiceListVirtualInterfaceRoutes) onOvertureServiceListVirtualInterfaceRoutes();
        else otherwise(Value);
    }
}
