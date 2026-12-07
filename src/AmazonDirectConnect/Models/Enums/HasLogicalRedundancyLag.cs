using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

/// <summary>
/// Indicates whether the LAG supports a secondary BGP peer in the same address family (IPv4/IPv6).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HasLogicalRedundancyLag>))]
public sealed class HasLogicalRedundancyLag : OpenStringEnum<HasLogicalRedundancyLag>
{
    private HasLogicalRedundancyLag(string value) : base(value)
    {
    }

    public static readonly HasLogicalRedundancyLag Unknown = new("unknown");

    public static readonly HasLogicalRedundancyLag Yes = new("yes");

    public static readonly HasLogicalRedundancyLag No = new("no");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onYes,
        Func<TResult> onNo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Yes => onYes(),
            _ when this == No => onNo(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onYes, Action onNo, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Yes) onYes();
        else if (this == No) onNo();
        else otherwise(Value);
    }
}
