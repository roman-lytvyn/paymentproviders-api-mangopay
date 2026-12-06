using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayBankAccountsApi
{
    [Post("/v2.01/users/{userId}/bankaccounts/iban")]
    Task<ApiResponse<IBANBankAccountResponse>> CreateIbanBankAccount(string userId, [Body] CreateAnIBANBankAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/bankaccounts/us")]
    Task<ApiResponse<CreateAUSBankAccountResponse>> CreateUsBankAccount(string userId, [Body] CreateAUSBankAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/bankaccounts/ca")]
    Task<ApiResponse<CreateACABankAccountResponse>> CreateCaBankAccount(string userId, [Body] CreateACABankAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/bankaccounts/gb")]
    Task<ApiResponse<CreateAGBBankAccountResponse>> CreateGbBankAccount(string userId, [Body] CreateAGBBankAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/users/{userId}/bankaccounts/other")]
    Task<ApiResponse<CreateAnOTHERBankAccountResponse>> CreateOtherBankAccount(string userId, [Body] CreateAnOTHERBankAccountRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/bankaccounts/{bankAccountId}")]
    Task<ApiResponse<ViewABankAccountResponse>> GetBankAccount(string userId, string bankAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/users/{userId}/bankaccounts/{bankAccountId}")]
    Task<ApiResponse<IBANBankAccountResponse>> DeactivateBankAccount(string userId, string bankAccountId, [Body] DeactivateABankingAliasRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/bankaccounts")]
    Task<ApiResponse<ListBankAccountsForAUserResponse>> ListBankAccountsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
