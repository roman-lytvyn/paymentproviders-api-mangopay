using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class KycDocumentsService
{
    private readonly MangopayTransport _transport;

    internal KycDocumentsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListAllKYCDocumentsResponse>> ListKycDocumentsUserAsync(string userId, KycDocumentsListKycDocumentsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KycDocumentsApi.ListKycDocumentsUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<KYCDocumentResponse>> CreateKycDocumentAsync(string userId, CreateAKYCDocumentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KycDocumentsApi.CreateKycDocument(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<Dictionary<string, dynamic>>> CreateKycDocumentPageAsync(string userId, string kycDocumentId, UploadAClientLogoRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KycDocumentsApi.CreateKycDocumentPage(userId, kycDocumentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<KYCDocumentResponse>> SubmitKycDocumentAsync(string userId, string kycDocumentId, SubmitAKYCDocumentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KycDocumentsApi.SubmitKycDocument(userId, kycDocumentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<KYCDocumentResponse>> GetKycDocumentAsync(string kycDocumentId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KycDocumentsApi.GetKycDocument(kycDocumentId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllKYCDocumentsResponse>> ListKycDocumentsAsync(KycDocumentsListKycDocumentsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.KycDocumentsApi.ListKycDocuments(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
