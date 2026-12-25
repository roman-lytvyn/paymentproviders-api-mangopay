using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class CardRegistrationsService
{
    private readonly MangopayTransport _transport;

    internal CardRegistrationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CardRegistrationResponse>> CreateCardRegistrationAsync(CreateACardRegistrationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardRegistrationsApi.CreateCardRegistration(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CardRegistrationResponse>> GetCardRegistrationAsync(string cardRegistrationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardRegistrationsApi.GetCardRegistration(cardRegistrationId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CardRegistrationResponse>> UpdateCardRegistrationAsync(string cardRegistrationId, UpdateACardRegistrationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardRegistrationsApi.UpdateCardRegistration(cardRegistrationId, request, _transport.Headers(requestOptions), cancellationToken));
}
