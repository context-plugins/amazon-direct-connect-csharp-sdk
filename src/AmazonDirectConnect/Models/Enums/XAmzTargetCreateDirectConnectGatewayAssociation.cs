using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDirectConnectGatewayAssociation>))]
public sealed class XAmzTargetCreateDirectConnectGatewayAssociation : OpenStringEnum<XAmzTargetCreateDirectConnectGatewayAssociation>
{
    private XAmzTargetCreateDirectConnectGatewayAssociation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDirectConnectGatewayAssociation OvertureServiceCreateDirectConnectGatewayAssociation = new(
        "OvertureService.CreateDirectConnectGatewayAssociation");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateDirectConnectGatewayAssociation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceCreateDirectConnectGatewayAssociation => onOvertureServiceCreateDirectConnectGatewayAssociation(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateDirectConnectGatewayAssociation, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceCreateDirectConnectGatewayAssociation) onOvertureServiceCreateDirectConnectGatewayAssociation();
        else otherwise(Value);
    }
}
