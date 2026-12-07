using System.Net.Http;

namespace AmazonEventbridgeScheduler.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
