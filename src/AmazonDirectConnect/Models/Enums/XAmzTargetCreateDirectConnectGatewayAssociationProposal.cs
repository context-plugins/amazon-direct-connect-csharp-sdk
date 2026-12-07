using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDirectConnectGatewayAssociationProposal>))]
public sealed class XAmzTargetCreateDirectConnectGatewayAssociationProposal : OpenStringEnum<XAmzTargetCreateDirectConnectGatewayAssociationProposal>
{
    private XAmzTargetCreateDirectConnectGatewayAssociationProposal(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDirectConnectGatewayAssociationProposal OvertureServiceCreateDirectConnectGatewayAssociationProposal = new(
        "OvertureService.CreateDirectConnectGatewayAssociationProposal");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateDirectConnectGatewayAssociationProposal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceCreateDirectConnectGatewayAssociationProposal => onOvertureServiceCreateDirectConnectGatewayAssociationProposal(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateDirectConnectGatewayAssociationProposal, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceCreateDirectConnectGatewayAssociationProposal) onOvertureServiceCreateDirectConnectGatewayAssociationProposal();
        else otherwise(Value);
    }
}
