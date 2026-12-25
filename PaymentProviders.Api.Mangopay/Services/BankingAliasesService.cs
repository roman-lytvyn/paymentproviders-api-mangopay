using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class BankingAliasesService
{
    private readonly MangopayTransport _transport;

    internal BankingAliasesService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CreateAnIBANBankingAliasResponse>> CreateIbanBankingAliasAsync(string walletId, CreateAnIBANBankingAliasRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankingAliasesApi.CreateIbanBankingAlias(walletId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewABankingAliasResponse>> GetBankingAliasAsync(string bankingAliasId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankingAliasesApi.GetBankingAlias(bankingAliasId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DeactivateABankingAliasResponse>> DeactivateBankingAliasAsync(string bankingAliasId, DeactivateABankingAliasRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankingAliasesApi.DeactivateBankingAlias(bankingAliasId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewABankingAliasForAWalletResponse>> GetBankingAliasWalletAsync(string walletId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankingAliasesApi.GetBankingAliasWallet(walletId, _transport.Headers(requestOptions), cancellationToken));
}
