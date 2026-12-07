using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateConnectionsFromResiliencyGroup>))]
public sealed class XAmzTargetDisassociateConnectionsFromResiliencyGroup : OpenStringEnum<XAmzTargetDisassociateConnectionsFromResiliencyGroup>
{
    private XAmzTargetDisassociateConnectionsFromResiliencyGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateConnectionsFromResiliencyGroup OvertureServiceDisassociateConnectionsFromResiliencyGroup = new(
        "OvertureService.DisassociateConnectionsFromResiliencyGroup");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDisassociateConnectionsFromResiliencyGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDisassociateConnectionsFromResiliencyGroup => onOvertureServiceDisassociateConnectionsFromResiliencyGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDisassociateConnectionsFromResiliencyGroup, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDisassociateConnectionsFromResiliencyGroup) onOvertureServiceDisassociateConnectionsFromResiliencyGroup();
        else otherwise(Value);
    }
}
