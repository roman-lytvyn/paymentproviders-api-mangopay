using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayRepudiationsApi
{
    [Get("/v2.01/repudiations/{repudiationId}")]
    Task<ApiResponse<RepudiationResponse>> GetRepudiation(string repudiationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
