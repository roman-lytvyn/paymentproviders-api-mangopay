using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayPaymentMethodMetadataApi
{
    [Post("/v2.01/payment-methods/metadata")]
    Task<ApiResponse<LookUpMetadataForAPaymentMethodResponse>> LookupPaymentMethodMetadata([Body] LookUpMetadataForAPaymentMethodRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
