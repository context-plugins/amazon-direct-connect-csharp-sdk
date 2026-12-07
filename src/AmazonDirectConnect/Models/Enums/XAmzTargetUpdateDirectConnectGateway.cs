using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDirectConnectGateway>))]
public sealed class XAmzTargetUpdateDirectConnectGateway : OpenStringEnum<XAmzTargetUpdateDirectConnectGateway>
{
    private XAmzTargetUpdateDirectConnectGateway(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDirectConnectGateway OvertureServiceUpdateDirectConnectGateway = new(
        "OvertureService.UpdateDirectConnectGateway");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateDirectConnectGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceUpdateDirectConnectGateway => onOvertureServiceUpdateDirectConnectGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateDirectConnectGateway, Action<string> otherwise)
    {
        if (this == OvertureServiceUpdateDirectConnectGateway) onOvertureServiceUpdateDirectConnectGateway();
        else otherwise(Value);
    }
}
