using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmConnection>))]
public sealed class XAmzTargetConfirmConnection : OpenStringEnum<XAmzTargetConfirmConnection>
{
    private XAmzTargetConfirmConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmConnection OvertureServiceConfirmConnection = new(
        "OvertureService.ConfirmConnection");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceConfirmConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceConfirmConnection => onOvertureServiceConfirmConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceConfirmConnection, Action<string> otherwise)
    {
        if (this == OvertureServiceConfirmConnection) onOvertureServiceConfirmConnection();
        else otherwise(Value);
    }
}
