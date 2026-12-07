using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDirectConnectGatewayAssociationProposals>))]
public sealed class XAmzTargetDescribeDirectConnectGatewayAssociationProposals : OpenStringEnum<XAmzTargetDescribeDirectConnectGatewayAssociationProposals>
{
    private XAmzTargetDescribeDirectConnectGatewayAssociationProposals(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDirectConnectGatewayAssociationProposals OvertureServiceDescribeDirectConnectGatewayAssociationProposals = new(
        "OvertureService.DescribeDirectConnectGatewayAssociationProposals");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeDirectConnectGatewayAssociationProposals,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDescribeDirectConnectGatewayAssociationProposals => onOvertureServiceDescribeDirectConnectGatewayAssociationProposals(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeDirectConnectGatewayAssociationProposals,
        Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDescribeDirectConnectGatewayAssociationProposals) onOvertureServiceDescribeDirectConnectGatewayAssociationProposals();
        else otherwise(Value);
    }
}
