using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateHostedConnection>))]
public sealed class XAmzTargetAssociateHostedConnection : OpenStringEnum<XAmzTargetAssociateHostedConnection>
{
    private XAmzTargetAssociateHostedConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateHostedConnection OvertureServiceAssociateHostedConnection = new(
        "OvertureService.AssociateHostedConnection");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAssociateHostedConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceAssociateHostedConnection => onOvertureServiceAssociateHostedConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAssociateHostedConnection, Action<string> otherwise)
    {
        if (this == OvertureServiceAssociateHostedConnection) onOvertureServiceAssociateHostedConnection();
        else otherwise(Value);
    }
}
