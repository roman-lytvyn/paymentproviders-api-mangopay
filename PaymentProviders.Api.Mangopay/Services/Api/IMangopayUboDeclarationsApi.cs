using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayUboDeclarationsApi
{
    [Get("/v2.01/users/{userId}/kyc/ubodeclarations")]
    Task<ApiResponse<UBODeclarationResponse>> ListUboDeclarationsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/kyc/ubodeclarations")]
    Task<ApiResponse<UBODeclarationResponse>> CreateUboDeclaration(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/kyc/ubodeclarations/{uboDeclarationId}/ubos")]
    Task<ApiResponse<UBOResponse>> CreateUbo(string userId, string uboDeclarationId, [Body] CreateAUBORequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/users/{userId}/kyc/ubodeclarations/{uboDeclarationId}")]
    Task<ApiResponse<UBODeclarationResponse>> SubmitUboDeclaration(string userId, string uboDeclarationId, [Body] SubmitADisputeDocumentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/kyc/ubodeclarations/{uboDeclarationId}/ubos/{uboId}")]
    Task<ApiResponse<UBOResponse>> GetUbo(string userId, string uboDeclarationId, string uboId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/users/{userId}/kyc/ubodeclarations/{uboDeclarationId}/ubos/{uboId}")]
    Task<ApiResponse<UBOResponse>> UpdateUbo(string userId, string uboDeclarationId, string uboId, [Body] UpdateAUBORequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/kyc/ubodeclarations/{uboDeclarationId}")]
    Task<ApiResponse<UBODeclarationResponse>> GetUboDeclaration(string uboDeclarationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
