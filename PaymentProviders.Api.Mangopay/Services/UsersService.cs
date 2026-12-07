using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class UsersService
{
    private readonly MangopayTransport _transport;

    internal UsersService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<NaturalUserSCAResponse>> CreateNaturalUserScaAsync(CreateANaturalUserSCARequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.CreateNaturalUserSca(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<NaturalUserSCAResponse>> UpdateNaturalUserScaAsync(string userId, UpdateANaturalUserSCARequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.UpdateNaturalUserSca(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<NaturalUserSCAResponse>> CategorizeNaturalUserAsync(string userId, CategorizeANaturalUserRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.CategorizeNaturalUser(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<LegalUserSCAResponse>> CreateLegalUserScaAsync(CreateALegalUserSCARequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.CreateLegalUserSca(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<LegalUserSCAResponse>> UpdateLegalUserScaAsync(string userId, UpdateALegalUserSCARequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.UpdateLegalUserSca(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<LegalUserSCAResponse>> CategorizeLegalUserAsync(string userId, CategorizeALegalUserRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.CategorizeLegalUser(userId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<EnrollUserManageProxyConsentResponse>> EnrollUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.EnrollUser(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<EnrollUserManageProxyConsentResponse>> ManageProxyConsentAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.ManageProxyConsent(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewTheSCAStatusOfAUserResponse>> GetUserScaStatusAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.GetUserScaStatus(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewAUserSCAResponse>> GetUserScaAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.GetUserSca(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<List<ListAllUsersResponseItems>>> ListUsersAsync(UsersListUsersOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.ListUsers(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<Dictionary<string, dynamic>>> CloseNaturalUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.CloseNaturalUser(userId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<Dictionary<string, dynamic>>> CloseLegalUserAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UsersApi.CloseLegalUser(userId, _transport.Headers(requestOptions), cancellationToken));
}
