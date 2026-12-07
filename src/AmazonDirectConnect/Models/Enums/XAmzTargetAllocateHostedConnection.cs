using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAllocateHostedConnection>))]
public sealed class XAmzTargetAllocateHostedConnection : OpenStringEnum<XAmzTargetAllocateHostedConnection>
{
    private XAmzTargetAllocateHostedConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAllocateHostedConnection OvertureServiceAllocateHostedConnection = new(
        "OvertureService.AllocateHostedConnection");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAllocateHostedConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceAllocateHostedConnection => onOvertureServiceAllocateHostedConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAllocateHostedConnection, Action<string> otherwise)
    {
        if (this == OvertureServiceAllocateHostedConnection) onOvertureServiceAllocateHostedConnection();
        else otherwise(Value);
    }
}
