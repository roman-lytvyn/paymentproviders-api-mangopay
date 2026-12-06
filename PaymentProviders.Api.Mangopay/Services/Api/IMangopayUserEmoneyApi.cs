using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayUserEmoneyApi
{
    [Get("/v2.01/users/{userId}/emoney/{year}/{month}")]
    Task<ApiResponse<ViewUserEMoneyResponse>> GetUserEmoney(string userId, string year, string month, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
