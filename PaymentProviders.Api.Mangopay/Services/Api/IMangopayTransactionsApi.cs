using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayTransactionsApi
{
    [Get("/v2.01/users/{userId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/wallets/{walletId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsWallet(string walletId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/clients/wallets/{fundsType}/{currency}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsClientWallet(string fundsType, string currency, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cards/{cardId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsCard(string cardId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cards/fingerprints/{fingerprint}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsCardFingerprint(string fingerprint, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/preauthorizations/{preauthorizationId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsPreauthorization(string preauthorizationId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/extended-preauthorizations/{extendedPreauthorizationId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsExtendedPreauthorization(string extendedPreauthorizationId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/bankaccounts/{bankAccountId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsBankAccount(string bankAccountId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/mandates/{mandateId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsMandate(string mandateId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/disputes/{disputeId}/transactions")]
    Task<ApiResponse<ListTransactionsResponse>> ListTransactionsDispute(string disputeId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
