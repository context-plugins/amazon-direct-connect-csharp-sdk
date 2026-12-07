using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDirectConnectGatewayAssociation>))]
public sealed class XAmzTargetDeleteDirectConnectGatewayAssociation : OpenStringEnum<XAmzTargetDeleteDirectConnectGatewayAssociation>
{
    private XAmzTargetDeleteDirectConnectGatewayAssociation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDirectConnectGatewayAssociation OvertureServiceDeleteDirectConnectGatewayAssociation = new(
        "OvertureService.DeleteDirectConnectGatewayAssociation");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteDirectConnectGatewayAssociation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDeleteDirectConnectGatewayAssociation => onOvertureServiceDeleteDirectConnectGatewayAssociation(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteDirectConnectGatewayAssociation, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDeleteDirectConnectGatewayAssociation) onOvertureServiceDeleteDirectConnectGatewayAssociation();
        else otherwise(Value);
    }
}
