using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class TransfersService
{
    private readonly MangopayTransport _transport;

    internal TransfersService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CreateATransferResponse>> CreateTransferAsync(CreateATransferRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.CreateTransfer(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewATransferResponse>> GetTransferAsync(string transferId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.GetTransfer(transferId, _transport.Headers(requestOptions), cancellationToken));
}
