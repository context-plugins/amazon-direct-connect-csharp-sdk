using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteConnection>))]
public sealed class XAmzTargetDeleteConnection : OpenStringEnum<XAmzTargetDeleteConnection>
{
    private XAmzTargetDeleteConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteConnection OvertureServiceDeleteConnection = new(
        "OvertureService.DeleteConnection");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteConnection => onOvertureServiceDeleteConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteConnection, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteConnection) onOvertureServiceDeleteConnection();
        else otherwise(Value);
    }
}
