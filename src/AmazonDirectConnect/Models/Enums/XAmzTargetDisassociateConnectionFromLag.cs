using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateConnectionFromLag>))]
public sealed class XAmzTargetDisassociateConnectionFromLag : OpenStringEnum<XAmzTargetDisassociateConnectionFromLag>
{
    private XAmzTargetDisassociateConnectionFromLag(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateConnectionFromLag OvertureServiceDisassociateConnectionFromLag = new(
        "OvertureService.DisassociateConnectionFromLag");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDisassociateConnectionFromLag,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDisassociateConnectionFromLag => onOvertureServiceDisassociateConnectionFromLag(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDisassociateConnectionFromLag, Action<string> otherwise)
    {
        if (this == OvertureServiceDisassociateConnectionFromLag) onOvertureServiceDisassociateConnectionFromLag();
        else otherwise(Value);
    }
}
