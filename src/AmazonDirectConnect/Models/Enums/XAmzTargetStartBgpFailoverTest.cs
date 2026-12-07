using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartBgpFailoverTest>))]
public sealed class XAmzTargetStartBgpFailoverTest : OpenStringEnum<XAmzTargetStartBgpFailoverTest>
{
    private XAmzTargetStartBgpFailoverTest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartBgpFailoverTest OvertureServiceStartBgpFailoverTest = new(
        "OvertureService.StartBgpFailoverTest");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceStartBgpFailoverTest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceStartBgpFailoverTest => onOvertureServiceStartBgpFailoverTest(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceStartBgpFailoverTest, Action<string> otherwise)
    {
        if (this == OvertureServiceStartBgpFailoverTest) onOvertureServiceStartBgpFailoverTest();
        else otherwise(Value);
    }
}
