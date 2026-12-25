using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayUserRegulatoryStatusApi
{
    [Get("/v2.01/users/{userId}/regulatory")]
    Task<ApiResponse<UserRegulatoryStatusResponse>> GetUserRegulatoryStatus(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
