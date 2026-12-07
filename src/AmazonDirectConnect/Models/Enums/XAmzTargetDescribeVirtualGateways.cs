using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeVirtualGateways>))]
public sealed class XAmzTargetDescribeVirtualGateways : OpenStringEnum<XAmzTargetDescribeVirtualGateways>
{
    private XAmzTargetDescribeVirtualGateways(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeVirtualGateways OvertureServiceDescribeVirtualGateways = new(
        "OvertureService.DescribeVirtualGateways");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeVirtualGateways,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeVirtualGateways => onOvertureServiceDescribeVirtualGateways(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeVirtualGateways, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeVirtualGateways) onOvertureServiceDescribeVirtualGateways();
        else otherwise(Value);
    }
}
