using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayIdealApi
{
    [Post("/v2.01/payins/payment-methods/ideal")]
    Task<ApiResponse<IDEALPayInResponse>> CreateIdealPayIn([Body] CreateAnIDEALPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
