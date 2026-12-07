using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDirectConnectGatewayAssociationProposal>))]
public sealed class XAmzTargetDeleteDirectConnectGatewayAssociationProposal : OpenStringEnum<XAmzTargetDeleteDirectConnectGatewayAssociationProposal>
{
    private XAmzTargetDeleteDirectConnectGatewayAssociationProposal(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDirectConnectGatewayAssociationProposal OvertureServiceDeleteDirectConnectGatewayAssociationProposal = new(
        "OvertureService.DeleteDirectConnectGatewayAssociationProposal");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteDirectConnectGatewayAssociationProposal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDeleteDirectConnectGatewayAssociationProposal => onOvertureServiceDeleteDirectConnectGatewayAssociationProposal(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteDirectConnectGatewayAssociationProposal, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDeleteDirectConnectGatewayAssociationProposal) onOvertureServiceDeleteDirectConnectGatewayAssociationProposal();
        else otherwise(Value);
    }
}
