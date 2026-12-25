using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class UboDeclarationsService
{
    private readonly MangopayTransport _transport;

    internal UboDeclarationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<UBODeclarationResponse>> ListUboDeclarationsUserAsync(string userId, UboDeclarationsListUboDeclarationsUserOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.ListUboDeclarationsUser(userId, MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UBODeclarationResponse>> CreateUboDeclarationAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.CreateUboDeclaration(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UBOResponse>> CreateUboAsync(string userId, string uboDeclarationId, CreateAUBORequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.CreateUbo(userId, uboDeclarationId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UBODeclarationResponse>> SubmitUboDeclarationAsync(string userId, string uboDeclarationId, SubmitADisputeDocumentRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.SubmitUboDeclaration(userId, uboDeclarationId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UBOResponse>> GetUboAsync(string userId, string uboDeclarationId, string uboId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.GetUbo(userId, uboDeclarationId, uboId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UBOResponse>> UpdateUboAsync(string userId, string uboDeclarationId, string uboId, UpdateAUBORequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.UpdateUbo(userId, uboDeclarationId, uboId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UBODeclarationResponse>> GetUboDeclarationAsync(string uboDeclarationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UboDeclarationsApi.GetUboDeclaration(uboDeclarationId, _transport.Headers(requestOptions), cancellationToken));
}
