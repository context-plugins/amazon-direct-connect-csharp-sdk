using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDirectConnectGateway>))]
public sealed class XAmzTargetCreateDirectConnectGateway : OpenStringEnum<XAmzTargetCreateDirectConnectGateway>
{
    private XAmzTargetCreateDirectConnectGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDirectConnectGateway OvertureServiceCreateDirectConnectGateway = new(
        "OvertureService.CreateDirectConnectGateway");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateDirectConnectGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceCreateDirectConnectGateway => onOvertureServiceCreateDirectConnectGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateDirectConnectGateway, Action<string> otherwise)
    {
        if (this == OvertureServiceCreateDirectConnectGateway) onOvertureServiceCreateDirectConnectGateway();
        else otherwise(Value);
    }
}
