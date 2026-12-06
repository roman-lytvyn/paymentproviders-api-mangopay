using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ApiResponsesService
{
    private readonly MangopayTransport _transport;

    internal ApiResponsesService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewAnApiResponse>> GetApiResponseAsync(string idempotencyKey, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApiResponsesApi.GetApiResponse(idempotencyKey, _transport.Headers(requestOptions), cancellationToken));
}
