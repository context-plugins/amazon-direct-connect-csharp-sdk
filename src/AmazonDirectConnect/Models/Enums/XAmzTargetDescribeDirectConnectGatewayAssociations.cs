using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDirectConnectGatewayAssociations>))]
public sealed class XAmzTargetDescribeDirectConnectGatewayAssociations : OpenStringEnum<XAmzTargetDescribeDirectConnectGatewayAssociations>
{
    private XAmzTargetDescribeDirectConnectGatewayAssociations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDirectConnectGatewayAssociations OvertureServiceDescribeDirectConnectGatewayAssociations = new(
        "OvertureService.DescribeDirectConnectGatewayAssociations");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeDirectConnectGatewayAssociations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDescribeDirectConnectGatewayAssociations => onOvertureServiceDescribeDirectConnectGatewayAssociations(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeDirectConnectGatewayAssociations, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDescribeDirectConnectGatewayAssociations) onOvertureServiceDescribeDirectConnectGatewayAssociations();
        else otherwise(Value);
    }
}
