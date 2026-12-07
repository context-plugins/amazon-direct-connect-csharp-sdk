using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopBgpFailoverTest>))]
public sealed class XAmzTargetStopBgpFailoverTest : OpenStringEnum<XAmzTargetStopBgpFailoverTest>
{
    private XAmzTargetStopBgpFailoverTest(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopBgpFailoverTest OvertureServiceStopBgpFailoverTest = new(
        "OvertureService.StopBgpFailoverTest");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceStopBgpFailoverTest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceStopBgpFailoverTest => onOvertureServiceStopBgpFailoverTest(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceStopBgpFailoverTest, Action<string> otherwise)
    {
        if (this == OvertureServiceStopBgpFailoverTest) onOvertureServiceStopBgpFailoverTest();
        else otherwise(Value);
    }
}
