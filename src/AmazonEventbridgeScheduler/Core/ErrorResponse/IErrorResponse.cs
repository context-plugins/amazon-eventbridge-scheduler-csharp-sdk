using System.Threading;
using System.Threading.Tasks;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
