using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class PreauthorizationsService
{
    private readonly MangopayTransport _transport;

    internal PreauthorizationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<PreauthorizationResponse>> CreatePreauthorizationAsync(CreateAPreauthorizationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.CreatePreauthorization(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PreauthorizationResponse>> GetPreauthorizationAsync(string preauthorizationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.GetPreauthorization(preauthorizationId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CancelOrValidateAPreauthorizationResponse>> CancelValidatePreauthorizationAsync(string preauthorizationId, CancelAnExtendedPreauthorizationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.CancelValidatePreauthorization(preauthorizationId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListPreauthorizationsForACardResponse>> ListPreauthorizationsCardAsync(string cardId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.ListPreauthorizationsCard(cardId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListPreauthorizationsForACardResponse>> ListPreauthorizationsUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.ListPreauthorizationsUser(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PreauthorizedPayInResponse>> CreatePreauthorizedPayInAsync(CreateAPreauthorizedPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreauthorizationsApi.CreatePreauthorizedPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
