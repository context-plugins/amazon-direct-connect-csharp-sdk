using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListVirtualInterfaceTestHistory>))]
public sealed class XAmzTargetListVirtualInterfaceTestHistory : OpenStringEnum<XAmzTargetListVirtualInterfaceTestHistory>
{
    private XAmzTargetListVirtualInterfaceTestHistory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListVirtualInterfaceTestHistory OvertureServiceListVirtualInterfaceTestHistory = new(
        "OvertureService.ListVirtualInterfaceTestHistory");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceListVirtualInterfaceTestHistory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceListVirtualInterfaceTestHistory => onOvertureServiceListVirtualInterfaceTestHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceListVirtualInterfaceTestHistory, Action<string> otherwise)
    {
        if (this == OvertureServiceListVirtualInterfaceTestHistory) onOvertureServiceListVirtualInterfaceTestHistory();
        else otherwise(Value);
    }
}
