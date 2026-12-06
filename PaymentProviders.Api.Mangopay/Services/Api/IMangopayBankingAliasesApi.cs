using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayBankingAliasesApi
{
    [Post("/v2.01/wallets/{walletId}/bankingaliases/iban")]
    Task<ApiResponse<CreateAnIBANBankingAliasResponse>> CreateIbanBankingAlias(string walletId, [Body] CreateAnIBANBankingAliasRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/bankingaliases/{bankingAliasId}")]
    Task<ApiResponse<ViewABankingAliasResponse>> GetBankingAlias(string bankingAliasId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/bankingaliases/{bankingAliasId}")]
    Task<ApiResponse<DeactivateABankingAliasResponse>> DeactivateBankingAlias(string bankingAliasId, [Body] DeactivateABankingAliasRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/wallets/{walletId}/bankingaliases")]
    Task<ApiResponse<ViewABankingAliasForAWalletResponse>> GetBankingAliasWallet(string walletId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
