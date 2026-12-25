using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class VirtualAccountsService
{
    private readonly MangopayTransport _transport;

    internal VirtualAccountsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewVirtualAccountAvailabilitiesResponse>> GetVirtualAccountAvailabilitiesAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualAccountsApi.GetVirtualAccountAvailabilities(_transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListVirtualAccountsForAWalletResponse>> ListVirtualAccountsWalletAsync(string walletId, VirtualAccountsListVirtualAccountsWalletOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualAccountsApi.ListVirtualAccountsWallet(walletId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<VirtualAccountResponse>> CreateVirtualAccountAsync(string walletId, CreateAVirtualAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualAccountsApi.CreateVirtualAccount(walletId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<VirtualAccountResponse>> GetVirtualAccountAsync(string walletId, string virtualAccountId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualAccountsApi.GetVirtualAccount(walletId, virtualAccountId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<VirtualAccountResponse>> DeactivateVirtualAccountAsync(string walletId, string virtualAccountId, DeactivateAVirtualAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VirtualAccountsApi.DeactivateVirtualAccount(walletId, virtualAccountId, request, _transport.Headers(requestOptions), cancellationToken));
}
