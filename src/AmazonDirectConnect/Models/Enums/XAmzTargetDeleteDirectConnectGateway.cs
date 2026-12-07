using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDirectConnectGateway>))]
public sealed class XAmzTargetDeleteDirectConnectGateway : OpenStringEnum<XAmzTargetDeleteDirectConnectGateway>
{
    private XAmzTargetDeleteDirectConnectGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDirectConnectGateway OvertureServiceDeleteDirectConnectGateway = new(
        "OvertureService.DeleteDirectConnectGateway");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteDirectConnectGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteDirectConnectGateway => onOvertureServiceDeleteDirectConnectGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteDirectConnectGateway, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteDirectConnectGateway) onOvertureServiceDeleteDirectConnectGateway();
        else otherwise(Value);
    }
}
