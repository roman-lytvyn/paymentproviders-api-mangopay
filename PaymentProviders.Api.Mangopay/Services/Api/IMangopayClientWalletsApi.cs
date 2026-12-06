using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayClientWalletsApi
{
    [Get("/v2.01/clients/wallets/{fundsType}/{currency}")]
    Task<ApiResponse<ClientWalletResponse>> GetClientWallet(string fundsType, string currency, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/clients/wallets")]
    Task<ApiResponse<ListAllClientWalletsResponse>> ListClientWallets([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/clients/wallets/{fundsType}")]
    Task<ApiResponse<ListAllClientWalletsResponse>> ListClientWalletsFundstype(string fundsType, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
