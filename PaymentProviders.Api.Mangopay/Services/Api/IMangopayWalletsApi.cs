using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayWalletsApi
{
    [Post("/v2.01/wallets")]
    Task<ApiResponse<UserWalletResponse>> CreateWallet([Body] CreateAWalletRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/wallets/{walletId}")]
    Task<ApiResponse<UserWalletResponse>> GetWallet(string walletId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/wallets/{walletId}")]
    Task<ApiResponse<UserWalletResponse>> UpdateWallet(string walletId, [Body] UpdateAWalletRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/wallets")]
    Task<ApiResponse<ListWalletsForAUserResponse>> ListWalletsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
