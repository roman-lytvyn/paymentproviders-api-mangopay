using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayMandatesApi
{
    [Post("/v2.01/mandates/directdebit/web")]
    Task<ApiResponse<MandateResponse>> CreateMandate([Body] CreateAMandateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/mandates/{mandateId}/cancel")]
    Task<ApiResponse<MandateResponse>> CancelMandate(string mandateId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/mandates/{mandateId}")]
    Task<ApiResponse<MandateResponse>> GetMandate(string mandateId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/mandates")]
    Task<ApiResponse<ListAllMandatesResponse>> ListMandates([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/mandates")]
    Task<ApiResponse<ListAllMandatesResponse>> ListMandatesUser(string userId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/recipients/{recipientId}/mandates")]
    Task<ApiResponse<ListAllMandatesResponse>> ListMandatesRecipient(string userId, string recipientId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/bankaccounts/{bankAccountId}/mandates")]
    Task<ApiResponse<ListAllMandatesResponse>> ListMandatesBankAccount(string userId, string bankAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
