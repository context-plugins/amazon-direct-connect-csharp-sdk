using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

/// <summary>
/// The billing mode to apply to the specified connections. The valid values are PayAsYouGo, FlatRateTier1, FlatRateTier2, FlatRateTier3, FlatRateTier4, and FlatRateTier5.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingModeUpdateConnectionsBillingModeRequest>))]
public sealed class BillingModeUpdateConnectionsBillingModeRequest : OpenStringEnum<BillingModeUpdateConnectionsBillingModeRequest>
{
    private BillingModeUpdateConnectionsBillingModeRequest(string value) : base(value)
    {
    }

    public static readonly BillingModeUpdateConnectionsBillingModeRequest PayAsYouGo = new("PayAsYouGo");

    public static readonly BillingModeUpdateConnectionsBillingModeRequest FlatRateTier1 = new("FlatRateTier1");

    public static readonly BillingModeUpdateConnectionsBillingModeRequest FlatRateTier2 = new("FlatRateTier2");

    public static readonly BillingModeUpdateConnectionsBillingModeRequest FlatRateTier3 = new("FlatRateTier3");

    public static readonly BillingModeUpdateConnectionsBillingModeRequest FlatRateTier4 = new("FlatRateTier4");

    public static readonly BillingModeUpdateConnectionsBillingModeRequest FlatRateTier5 = new("FlatRateTier5");

    public TResult Match<TResult>(Func<TResult> onPayAsYouGo,
        Func<TResult> onFlatRateTier1,
        Func<TResult> onFlatRateTier2,
        Func<TResult> onFlatRateTier3,
        Func<TResult> onFlatRateTier4,
        Func<TResult> onFlatRateTier5,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PayAsYouGo => onPayAsYouGo(),
            _ when this == FlatRateTier1 => onFlatRateTier1(),
            _ when this == FlatRateTier2 => onFlatRateTier2(),
            _ when this == FlatRateTier3 => onFlatRateTier3(),
            _ when this == FlatRateTier4 => onFlatRateTier4(),
            _ when this == FlatRateTier5 => onFlatRateTier5(),
            _ => otherwise(Value)
        };

    public void Match(Action onPayAsYouGo,
        Action onFlatRateTier1,
        Action onFlatRateTier2,
        Action onFlatRateTier3,
        Action onFlatRateTier4,
        Action onFlatRateTier5,
        Action<string> otherwise)
    {
        if (this == PayAsYouGo) onPayAsYouGo();
        else if (this == FlatRateTier1) onFlatRateTier1();
        else if (this == FlatRateTier2) onFlatRateTier2();
        else if (this == FlatRateTier3) onFlatRateTier3();
        else if (this == FlatRateTier4) onFlatRateTier4();
        else if (this == FlatRateTier5) onFlatRateTier5();
        else otherwise(Value);
    }
}
