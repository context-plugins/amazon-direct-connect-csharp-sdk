using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateConnection>))]
public sealed class XAmzTargetCreateConnection : OpenStringEnum<XAmzTargetCreateConnection>
{
    private XAmzTargetCreateConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateConnection OvertureServiceCreateConnection = new(
        "OvertureService.CreateConnection");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceCreateConnection => onOvertureServiceCreateConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateConnection, Action<string> otherwise)
    {
        if (this == OvertureServiceCreateConnection) onOvertureServiceCreateConnection();
        else otherwise(Value);
    }
}
