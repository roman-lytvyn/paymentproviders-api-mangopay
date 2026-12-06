using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayTransfersApi
{
    [Post("/v2.01/transfers")]
    Task<ApiResponse<CreateATransferResponse>> CreateTransfer([Body] CreateATransferRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/transfers/{transferId}")]
    Task<ApiResponse<ViewATransferResponse>> GetTransfer(string transferId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
