using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayClientApi
{
    [Get("/v2.01/clients")]
    Task<ApiResponse<ClientResponse>> GetClient([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/clients")]
    Task<ApiResponse<UpdateAClientResponse>> UpdateClient([Body] UpdateAClientRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/clients/logo")]
    Task<ApiResponse<Dictionary<string, dynamic>>> UploadClientLogo([Body] UploadAClientLogoRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
