using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class RecipientsService
{
    private readonly MangopayTransport _transport;

    internal RecipientsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewTheSchemaForARecipientResponse>> GetRecipientSchemaAsync(string payoutMethodType, string currency, string country, string recipientType, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.GetRecipientSchema(MangopayQuery.From(null).Add("PayoutMethodType", payoutMethodType).Add("Currency", currency).Add("Country", country).Add("RecipientType", recipientType).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<Dictionary<string, dynamic>>> ValidateRecipientDataAsync(string userId, ValidateDataForARecipientRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.ValidateRecipientData(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<RecipientListItem>>> ListRecipientsUserAsync(string userId, RecipientsListRecipientsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.ListRecipientsUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecipientResponse>> CreateRecipientAsync(string userId, CreateARecipientRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.CreateRecipient(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecipientResponse>> GetRecipientAsync(string recipientId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.GetRecipient(recipientId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DeactivateARecipientResponse>> DeactivateRecipientAsync(string recipientId, DeactivateARecipientRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.DeactivateRecipient(recipientId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewPayoutMethodsResponse>> GetPayoutMethodsAsync(string currency, string country, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.GetPayoutMethods(MangopayQuery.From(null).Add("Currency", currency).Add("Country", country).Values, _transport.Headers(requestOptions), cancellationToken));
}
