using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class WebhooksService
{
    private readonly MangopayTransport _transport;

    internal WebhooksService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListAllHooksResponse>> ListHooksAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.ListHooks(_transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<HookResponse>> CreateHookAsync(CreateAHookRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.CreateHook(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<HookResponse>> GetHookAsync(string hookId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.GetHook(hookId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<HookResponse>> UpdateHookAsync(string hookId, UpdateAHookRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.UpdateHook(hookId, request, _transport.Headers(requestOptions), cancellationToken));
}
