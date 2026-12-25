using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class CardsService
{
    private readonly MangopayTransport _transport;

    internal CardsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewACardResponse>> GetCardAsync(string cardId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.GetCard(cardId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DeactivateOrEditACardResponse>> DeactivateEditCardAsync(string cardId, DeactivateOrEditACardRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.DeactivateEditCard(cardId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListCardsForAFingerprintResponse>> ListCardsUserAsync(string userId, CardsListCardsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.ListCardsUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListCardsForAFingerprintResponse>> ListCardsFingerprintAsync(string fingerprint, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.ListCardsFingerprint(fingerprint, _transport.Headers(requestOptions), cancellationToken));
}
