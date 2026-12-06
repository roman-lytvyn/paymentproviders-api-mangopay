using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class MandatesService
{
    private readonly MangopayTransport _transport;

    internal MandatesService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<MandateResponse>> CreateMandateAsync(CreateAMandateRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.CreateMandate(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<MandateResponse>> CancelMandateAsync(string mandateId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.CancelMandate(mandateId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<MandateResponse>> GetMandateAsync(string mandateId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.GetMandate(mandateId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllMandatesResponse>> ListMandatesAsync(MandatesListMandatesOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.ListMandates(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllMandatesResponse>> ListMandatesUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.ListMandatesUser(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllMandatesResponse>> ListMandatesRecipientAsync(string userId, string recipientId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.ListMandatesRecipient(userId, recipientId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllMandatesResponse>> ListMandatesBankAccountAsync(string userId, string bankAccountId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.ListMandatesBankAccount(userId, bankAccountId, _transport.Headers(requestOptions), cancellationToken));
}
