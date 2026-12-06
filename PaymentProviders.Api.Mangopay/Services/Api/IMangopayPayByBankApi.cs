using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayPayByBankApi
{
    [Get("/v2.01/payment-methods/openbanking/metadata/supported-banks")]
    Task<ApiResponse<ViewSupportedBanksForPayByBankResponse>> GetSupportedBanksPayByBank([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/payment-methods/openbanking")]
    Task<ApiResponse<PayByBankPayInResponse>> CreatePayByBankPayIn([Body] CreateAPayByBankPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
