using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class BankAccountsService
{
    private readonly MangopayTransport _transport;

    internal BankAccountsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<IBANBankAccountResponse>> CreateIbanBankAccountAsync(string userId, CreateAnIBANBankAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.CreateIbanBankAccount(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAUSBankAccountResponse>> CreateUsBankAccountAsync(string userId, CreateAUSBankAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.CreateUsBankAccount(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateACABankAccountResponse>> CreateCaBankAccountAsync(string userId, CreateACABankAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.CreateCaBankAccount(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAGBBankAccountResponse>> CreateGbBankAccountAsync(string userId, CreateAGBBankAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.CreateGbBankAccount(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAnOTHERBankAccountResponse>> CreateOtherBankAccountAsync(string userId, CreateAnOTHERBankAccountRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.CreateOtherBankAccount(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewABankAccountResponse>> GetBankAccountAsync(string userId, string bankAccountId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.GetBankAccount(userId, bankAccountId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IBANBankAccountResponse>> DeactivateBankAccountAsync(string userId, string bankAccountId, DeactivateABankingAliasRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.DeactivateBankAccount(userId, bankAccountId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListBankAccountsForAUserResponse>> ListBankAccountsUserAsync(string userId, bool active, BankAccountsListBankAccountsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.ListBankAccountsUser(userId, MangopayQuery.From(options?.ToQuery()).Add("Active", active).Values, _transport.Headers(requestOptions), cancellationToken));
}
