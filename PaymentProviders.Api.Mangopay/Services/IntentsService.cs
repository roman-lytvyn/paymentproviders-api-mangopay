using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class IntentsService
{
    private readonly MangopayTransport _transport;

    internal IntentsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<List<string>>> ListIntentExternalProvidersAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.ListIntentExternalProviders(_transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<ListAllIntentsResponseItems>>> ListIntentsAsync(IntentsListIntentsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.ListIntents(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentResponse>> CreateIntentAsync(CreateAnIntentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.CreateIntent(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CancelAnIntentResponse>> CancelIntentAsync(string intentId, CancelAnIntentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.CancelIntent(intentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentCaptureResponse>> CreateIntentCaptureAsync(string intentId, CreateAnIntentCaptureRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.CreateIntentCapture(intentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentRefundResponse>> CreateIntentRefundAsync(string intentId, CreateAnIntentRefundRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.CreateIntentRefund(intentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentRefundResponse>> ReverseIntentRefundAsync(string intentId, string refundId, CreateAnIntentRefundRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.ReverseIntentRefund(intentId, refundId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentDisputeResponse>> CreateIntentDisputeAsync(string intentId, string captureId, CreateAnIntentDisputeRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.CreateIntentDispute(intentId, captureId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UpdateAnIntentDisputeResponse>> UpdateIntentDisputeAsync(string intentId, string captureId, string disputeId, UpdateAnIntentDisputeRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.UpdateIntentDispute(intentId, captureId, disputeId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewAnIntentResponse>> GetIntentAsync(string intentId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.GetIntent(intentId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentSplitsResponse>> CreateIntentSplitAsync(string intentId, CreateAnIntentSplitRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.CreateIntentSplit(intentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentSplitResponse>> GetIntentSplitAsync(string intentId, string splitId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.GetIntentSplit(intentId, splitId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentSplitsResponse>> UpdateIntentSplitAsync(string intentId, string splitId, CreateAnIntentSplitRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.UpdateIntentSplit(intentId, splitId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentSplitResponse>> ExecuteIntentSplitAsync(string intentId, string splitId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.ExecuteIntentSplit(intentId, splitId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<IntentSplitResponse>> ReverseIntentSplitAsync(string intentId, string splitId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.ReverseIntentSplit(intentId, splitId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<ListAllSplitsResponseItems>>> ListIntentSplitsAsync(IntentsListIntentSplitsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IntentsApi.ListIntentSplits(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
