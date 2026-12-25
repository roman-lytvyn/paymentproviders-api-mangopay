using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ClientWalletsService
{
    private readonly MangopayTransport _transport;

    internal ClientWalletsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ClientWalletResponse>> GetClientWalletAsync(string fundsType, string currency, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ClientWalletsApi.GetClientWallet(fundsType, currency, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllClientWalletsResponse>> ListClientWalletsAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ClientWalletsApi.ListClientWallets(_transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllClientWalletsResponse>> ListClientWalletsFundstypeAsync(string fundsType, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ClientWalletsApi.ListClientWalletsFundstype(fundsType, _transport.Headers(requestOptions), cancellationToken));
}
