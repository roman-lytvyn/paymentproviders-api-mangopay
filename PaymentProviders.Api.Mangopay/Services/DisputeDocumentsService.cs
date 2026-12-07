using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class DisputeDocumentsService
{
    private readonly MangopayTransport _transport;

    internal DisputeDocumentsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListAllDisputeDocumentsResponse>> ListDocumentsDisputeAsync(string disputeId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.ListDocumentsDispute(disputeId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeDocumentResponse>> CreateDisputeDocumentAsync(string disputeId, CreateADisputeDocumentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.CreateDisputeDocument(disputeId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeDocumentResponse>> GetDisputeDocumentAsync(string disputeDocumentId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.GetDisputeDocument(disputeDocumentId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeDocumentResponse>> SubmitDisputeDocumentAsync(string disputeId, string disputeDocumentId, SubmitADisputeDocumentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.SubmitDisputeDocument(disputeId, disputeDocumentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllDisputeDocumentsResponse>> ListDisputeDocumentsAsync(DisputeDocumentsListDisputeDocumentsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.ListDisputeDocuments(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<Dictionary<string, dynamic>>> CreateDisputeDocumentPageAsync(string disputeId, string disputeDocumentId, UploadAClientLogoRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.CreateDisputeDocumentPage(disputeId, disputeDocumentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<DisputeDocumentWeblinkResponse>> CreateWeblinkToViewDisputeDocumentPagesAsync(string disputeDocumentId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeDocumentsApi.CreateWeblinkToViewDisputeDocumentPages(disputeDocumentId, _transport.Headers(requestOptions), cancellationToken));
}
