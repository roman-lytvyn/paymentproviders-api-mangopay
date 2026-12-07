using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayUsersApi
{
    [Post("/v2.01/sca/users/natural")]
    Task<ApiResponse<NaturalUserSCAResponse>> CreateNaturalUserSca([Body] CreateANaturalUserSCARequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/sca/users/natural/{userId}")]
    Task<ApiResponse<NaturalUserSCAResponse>> UpdateNaturalUserSca(string userId, [Body] UpdateANaturalUserSCARequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/sca/users/natural/{userId}/category")]
    Task<ApiResponse<NaturalUserSCAResponse>> CategorizeNaturalUser(string userId, [Body] CategorizeANaturalUserRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/sca/users/legal")]
    Task<ApiResponse<LegalUserSCAResponse>> CreateLegalUserSca([Body] CreateALegalUserSCARequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/sca/users/legal/{userId}")]
    Task<ApiResponse<LegalUserSCAResponse>> UpdateLegalUserSca(string userId, [Body] UpdateALegalUserSCARequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/sca/users/legal/{userId}/category")]
    Task<ApiResponse<LegalUserSCAResponse>> CategorizeLegalUser(string userId, [Body] CategorizeALegalUserRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/sca/users/{userId}/enrollment")]
    Task<ApiResponse<EnrollUserManageProxyConsentResponse>> EnrollUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/sca/users/{userId}/consent")]
    Task<ApiResponse<EnrollUserManageProxyConsentResponse>> ManageProxyConsent(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/sca/users/{userId}/sca-status")]
    Task<ApiResponse<ViewTheSCAStatusOfAUserResponse>> GetUserScaStatus(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/sca/users/{userId}")]
    Task<ApiResponse<ViewAUserSCAResponse>> GetUserSca(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users")]
    Task<ApiResponse<List<ListAllUsersResponseItems>>> ListUsers([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2.01/users/natural/{userId}")]
    Task<ApiResponse<Dictionary<string, dynamic>>> CloseNaturalUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2.01/users/legal/{userId}")]
    Task<ApiResponse<Dictionary<string, dynamic>>> CloseLegalUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
