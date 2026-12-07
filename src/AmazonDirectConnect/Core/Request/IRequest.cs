using System.Net.Http;

namespace AmazonDirectConnect.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
