using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateConnection>))]
public sealed class XAmzTargetUpdateConnection : OpenStringEnum<XAmzTargetUpdateConnection>
{
    private XAmzTargetUpdateConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateConnection OvertureServiceUpdateConnection = new(
        "OvertureService.UpdateConnection");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceUpdateConnection => onOvertureServiceUpdateConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateConnection, Action<string> otherwise)
    {
        if (this == OvertureServiceUpdateConnection) onOvertureServiceUpdateConnection();
        else otherwise(Value);
    }
}
