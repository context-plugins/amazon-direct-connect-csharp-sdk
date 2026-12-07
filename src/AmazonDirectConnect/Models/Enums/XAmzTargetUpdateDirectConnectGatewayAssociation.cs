using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDirectConnectGatewayAssociation>))]
public sealed class XAmzTargetUpdateDirectConnectGatewayAssociation : OpenStringEnum<XAmzTargetUpdateDirectConnectGatewayAssociation>
{
    private XAmzTargetUpdateDirectConnectGatewayAssociation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDirectConnectGatewayAssociation OvertureServiceUpdateDirectConnectGatewayAssociation = new(
        "OvertureService.UpdateDirectConnectGatewayAssociation");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateDirectConnectGatewayAssociation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceUpdateDirectConnectGatewayAssociation => onOvertureServiceUpdateDirectConnectGatewayAssociation(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateDirectConnectGatewayAssociation, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceUpdateDirectConnectGatewayAssociation) onOvertureServiceUpdateDirectConnectGatewayAssociation();
        else otherwise(Value);
    }
}
