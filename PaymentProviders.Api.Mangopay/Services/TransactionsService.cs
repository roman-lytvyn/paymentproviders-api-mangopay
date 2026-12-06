using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class TransactionsService
{
    private readonly MangopayTransport _transport;

    internal TransactionsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsUserAsync(string userId, TransactionsListTransactionsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsWalletAsync(string walletId, TransactionsListTransactionsWalletOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsWallet(walletId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsClientWalletAsync(string fundsType, string currency, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsClientWallet(fundsType, currency, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsCardAsync(string cardId, TransactionsListTransactionsCardOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsCard(cardId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsCardFingerprintAsync(string fingerprint, TransactionsListTransactionsCardFingerprintOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsCardFingerprint(fingerprint, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsPreauthorizationAsync(string preauthorizationId, TransactionsListTransactionsPreauthorizationOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsPreauthorization(preauthorizationId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsExtendedPreauthorizationAsync(string extendedPreauthorizationId, TransactionsListTransactionsExtendedPreauthorizationOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsExtendedPreauthorization(extendedPreauthorizationId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsBankAccountAsync(string bankAccountId, TransactionsListTransactionsBankAccountOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsBankAccount(bankAccountId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsMandateAsync(string mandateId, TransactionsListTransactionsMandateOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsMandate(mandateId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListTransactionsResponse>> ListTransactionsDisputeAsync(string disputeId, TransactionsListTransactionsDisputeOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.ListTransactionsDispute(disputeId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
