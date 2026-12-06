using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayVirtualAccountsApi
{
    [Get("/v2.01/virtual-accounts/availability")]
    Task<ApiResponse<ViewVirtualAccountAvailabilitiesResponse>> GetVirtualAccountAvailabilities([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/wallets/{walletId}/virtual-accounts")]
    Task<ApiResponse<ListVirtualAccountsForAWalletResponse>> ListVirtualAccountsWallet(string walletId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/wallets/{walletId}/virtual-accounts")]
    Task<ApiResponse<VirtualAccountResponse>> CreateVirtualAccount(string walletId, [Body] CreateAVirtualAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/wallets/{walletId}/virtual-accounts/{virtualAccountId}")]
    Task<ApiResponse<VirtualAccountResponse>> GetVirtualAccount(string walletId, string virtualAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/wallets/{walletId}/virtual-accounts/{virtualAccountId}")]
    Task<ApiResponse<VirtualAccountResponse>> DeactivateVirtualAccount(string walletId, string virtualAccountId, [Body] DeactivateAVirtualAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
