using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayRecipientsApi
{
    [Get("/v2.01/recipients/schema")]
    Task<ApiResponse<ViewTheSchemaForARecipientResponse>> GetRecipientSchema([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/recipients/validate")]
    Task<ApiResponse<Dictionary<string, dynamic>>> ValidateRecipientData(string userId, [Body] ValidateDataForARecipientRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/recipients")]
    Task<ApiResponse<List<RecipientListItem>>> ListRecipientsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/recipients")]
    Task<ApiResponse<RecipientResponse>> CreateRecipient(string userId, [Body] CreateARecipientRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/recipients/{recipientId}")]
    Task<ApiResponse<RecipientResponse>> GetRecipient(string recipientId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/recipients/{recipientId}")]
    Task<ApiResponse<DeactivateARecipientResponse>> DeactivateRecipient(string recipientId, [Body] DeactivateARecipientRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/recipients/payout-methods")]
    Task<ApiResponse<ViewPayoutMethodsResponse>> GetPayoutMethods([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
