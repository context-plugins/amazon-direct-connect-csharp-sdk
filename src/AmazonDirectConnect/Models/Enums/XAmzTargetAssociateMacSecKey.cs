using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateMacSecKey>))]
public sealed class XAmzTargetAssociateMacSecKey : OpenStringEnum<XAmzTargetAssociateMacSecKey>
{
    private XAmzTargetAssociateMacSecKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateMacSecKey OvertureServiceAssociateMacSecKey = new(
        "OvertureService.AssociateMacSecKey");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAssociateMacSecKey, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceAssociateMacSecKey => onOvertureServiceAssociateMacSecKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAssociateMacSecKey, Action<string> otherwise)
    {
        if (this == OvertureServiceAssociateMacSecKey) onOvertureServiceAssociateMacSecKey();
        else otherwise(Value);
    }
}
