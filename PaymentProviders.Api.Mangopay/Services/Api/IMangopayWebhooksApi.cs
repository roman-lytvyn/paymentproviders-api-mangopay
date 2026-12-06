using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayWebhooksApi
{
    [Get("/v2.01/hooks")]
    Task<ApiResponse<ListAllHooksResponse>> ListHooks([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/hooks")]
    Task<ApiResponse<HookResponse>> CreateHook([Body] CreateAHookRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/hooks/{hookId}")]
    Task<ApiResponse<HookResponse>> GetHook(string hookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/hooks/{hookId}")]
    Task<ApiResponse<HookResponse>> UpdateHook(string hookId, [Body] UpdateAHookRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
