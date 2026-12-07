using AmazonEventbridgeScheduler.Core;
using AmazonEventbridgeScheduler.Core.Authentication;
using AmazonEventbridgeScheduler.Core.Authentication.ApiKey;

namespace AmazonEventbridgeScheduler;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEventbridgeSchedulerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EVENTBRIDGE_SCHEDULER_SIGV4"));
    }
}
