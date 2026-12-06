using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class WalletsService
{
    private readonly MangopayTransport _transport;

    internal WalletsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<UserWalletResponse>> CreateWalletAsync(CreateAWalletRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WalletsApi.CreateWallet(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UserWalletResponse>> GetWalletAsync(string walletId, WalletsGetWalletOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WalletsApi.GetWallet(walletId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UserWalletResponse>> UpdateWalletAsync(string walletId, UpdateAWalletRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WalletsApi.UpdateWallet(walletId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListWalletsForAUserResponse>> ListWalletsUserAsync(string userId, WalletsListWalletsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WalletsApi.ListWalletsUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
