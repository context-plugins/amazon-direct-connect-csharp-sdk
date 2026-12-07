using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateMacSecKey>))]
public sealed class XAmzTargetDisassociateMacSecKey : OpenStringEnum<XAmzTargetDisassociateMacSecKey>
{
    private XAmzTargetDisassociateMacSecKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateMacSecKey OvertureServiceDisassociateMacSecKey = new(
        "OvertureService.DisassociateMacSecKey");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDisassociateMacSecKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDisassociateMacSecKey => onOvertureServiceDisassociateMacSecKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDisassociateMacSecKey, Action<string> otherwise)
    {
        if (this == OvertureServiceDisassociateMacSecKey) onOvertureServiceDisassociateMacSecKey();
        else otherwise(Value);
    }
}
