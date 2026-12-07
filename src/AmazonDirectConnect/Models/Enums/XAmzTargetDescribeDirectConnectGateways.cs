using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDirectConnectGateways>))]
public sealed class XAmzTargetDescribeDirectConnectGateways : OpenStringEnum<XAmzTargetDescribeDirectConnectGateways>
{
    private XAmzTargetDescribeDirectConnectGateways(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDirectConnectGateways OvertureServiceDescribeDirectConnectGateways = new(
        "OvertureService.DescribeDirectConnectGateways");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeDirectConnectGateways,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDescribeDirectConnectGateways => onOvertureServiceDescribeDirectConnectGateways(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeDirectConnectGateways, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeDirectConnectGateways) onOvertureServiceDescribeDirectConnectGateways();
        else otherwise(Value);
    }
}
