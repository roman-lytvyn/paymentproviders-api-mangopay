using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class CardValidationsService
{
    private readonly MangopayTransport _transport;

    internal CardValidationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CardValidationResponse>> CreateCardValidationAsync(string cardId, CreateACardValidationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardValidationsApi.CreateCardValidation(cardId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CardValidationResponse>> GetCardValidationAsync(string cardId, string validationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardValidationsApi.GetCardValidation(cardId, validationId, _transport.Headers(requestOptions), cancellationToken));
}
