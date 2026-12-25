using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ExtendedPreauthorizationsService
{
    private readonly MangopayTransport _transport;

    internal ExtendedPreauthorizationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CardExtendedPreauthorizationResponse>> CreateCardExtendedPreauthorizationAsync(CreateACardExtendedPreauthorizationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExtendedPreauthorizationsApi.CreateCardExtendedPreauthorization(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ExtendedPreauthorizationResponse>> GetExtendedPreauthorizationAsync(string extendedPreauthorizationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExtendedPreauthorizationsApi.GetExtendedPreauthorization(extendedPreauthorizationId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ExtendedPreauthorizationResponse>> CancelExtendedPreauthorizationAsync(string extendedPreauthorizationId, CancelAnExtendedPreauthorizationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExtendedPreauthorizationsApi.CancelExtendedPreauthorization(extendedPreauthorizationId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<ExtendedPreauthorizationResponse>>> ListExtendedPreauthorizationsCardAsync(string cardId, string paymentStatus, ExtendedPreauthorizationsListExtendedPreauthorizationsCardOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExtendedPreauthorizationsApi.ListExtendedPreauthorizationsCard(cardId, MangopayQuery.From(options?.ToQuery()).Add("PaymentStatus", paymentStatus).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<ExtendedPreauthorizationResponse>>> ListExtendedPreauthorizationsUserAsync(string userId, string paymentStatus, ExtendedPreauthorizationsListExtendedPreauthorizationsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExtendedPreauthorizationsApi.ListExtendedPreauthorizationsUser(userId, MangopayQuery.From(options?.ToQuery()).Add("PaymentStatus", paymentStatus).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ExtendedPreauthorizedPayInResponse>> CreateExtendedPreauthorizedPayInAsync(CreateAnExtendedPreauthorizedPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExtendedPreauthorizationsApi.CreateExtendedPreauthorizedPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
