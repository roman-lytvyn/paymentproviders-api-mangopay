using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class DisputesService
{
    private readonly MangopayTransport _transport;

    internal DisputesService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<DisputeResponse>> GetDisputeAsync(string disputeId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.GetDispute(disputeId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeResponse>> UpdateDisputeAsync(string disputeId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.UpdateDispute(disputeId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeResponse>> SubmitDisputeAsync(string disputeId, SubmitADisputeRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.SubmitDispute(disputeId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeResponse>> CloseDisputeAsync(string disputeId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.CloseDispute(disputeId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllDisputesResponse>> ListDisputesAsync(DisputesListDisputesOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListDisputes(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllDisputesResponse>> ListDisputesSettlementAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListDisputesSettlement(_transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllDisputesResponse>> ListDisputesPayInAsync(string payInId, DisputesListDisputesPayInOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListDisputesPayIn(payInId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllDisputesResponse>> ListDisputesUserAsync(string userId, DisputesListDisputesUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListDisputesUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllDisputesResponse>> ListDisputesWalletAsync(string walletId, DisputesListDisputesWalletOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListDisputesWallet(walletId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
