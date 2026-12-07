using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class IdvSessionsService
{
    private readonly MangopayTransport _transport;

    internal IdvSessionsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListIDVSessionsForAUserResponse>> ListIdvSessionsUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdvSessionsApi.ListIdvSessionsUser(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAnIDVSessionResponse>> CreateIdvSessionAsync(string userId, CreateAnIDVSessionRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdvSessionsApi.CreateIdvSession(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewAnIDVSessionResponse>> GetIdvSessionAsync(string idvSessionId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdvSessionsApi.GetIdvSession(idvSessionId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RetryPscSessionResponse>> RetryPscSessionAsync(string idvSessionId, string pscId, Dictionary<string, dynamic>? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdvSessionsApi.RetryPscSession(idvSessionId, pscId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<PSCSessionListItem>>> ListPscSessionsUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdvSessionsApi.ListPscSessionsUser(userId, _transport.Headers(requestOptions), cancellationToken));
}
