using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class RefundsService
{
    private readonly MangopayTransport _transport;

    internal RefundsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListRefundsForAPayInResponse>> ListRefundsPayInAsync(string payInId, RefundsListRefundsPayInOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.ListRefundsPayIn(payInId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PayInRefundResponse>> CreateRefundPayInAsync(string payInId, CreateARefundForAPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.CreateRefundPayIn(payInId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListRefundsForATransferResponse>> ListRefundsTransferAsync(string transferId, RefundsListRefundsTransferOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.ListRefundsTransfer(transferId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<TransferRefundResponse>> CreateRefundTransferAsync(string transferId, CreateARefundForATransferRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.CreateRefundTransfer(transferId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewARefundResponse>> GetRefundAsync(string refundId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.GetRefund(refundId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListRefundsForAPayoutResponse>> ListRefundsPayoutAsync(string payoutId, RefundsListRefundsPayoutOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.ListRefundsPayout(payoutId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListRefundsForARepudiationResponse>> ListRefundsRepudiationAsync(string repudiationId, RefundsListRefundsRepudiationOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.ListRefundsRepudiation(repudiationId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
