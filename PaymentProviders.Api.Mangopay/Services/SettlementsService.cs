using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class SettlementsService
{
    private readonly MangopayTransport _transport;

    internal SettlementsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<List<SettlementResponse>>> ListSettlementsAsync(SettlementsListSettlementsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.ListSettlements(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<SettlementFileUploadResponse>> CreateSettlementAsync(CreateASettlementAndGenerateASecureURLForFileUploadRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.CreateSettlement(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<SettlementResponse>> GetSettlementAsync(string settlementId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.GetSettlement(settlementId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<SettlementFileUploadResponse>> UpdateSettlementAsync(string settlementId, CreateASettlementAndGenerateASecureURLForFileUploadRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.UpdateSettlement(settlementId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<SettlementResponse>> CancelSettlementAsync(string settlementId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.CancelSettlement(settlementId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewValidationErrorsForASettlementResponse>> GetSettlementValidationsAsync(string settlementId, SettlementsGetSettlementValidationsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.GetSettlementValidations(settlementId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
