using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDirectConnectGatewayAttachments>))]
public sealed class XAmzTargetDescribeDirectConnectGatewayAttachments : OpenStringEnum<XAmzTargetDescribeDirectConnectGatewayAttachments>
{
    private XAmzTargetDescribeDirectConnectGatewayAttachments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDirectConnectGatewayAttachments OvertureServiceDescribeDirectConnectGatewayAttachments = new(
        "OvertureService.DescribeDirectConnectGatewayAttachments");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeDirectConnectGatewayAttachments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDescribeDirectConnectGatewayAttachments => onOvertureServiceDescribeDirectConnectGatewayAttachments(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeDirectConnectGatewayAttachments, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDescribeDirectConnectGatewayAttachments) onOvertureServiceDescribeDirectConnectGatewayAttachments();
        else otherwise(Value);
    }
}
