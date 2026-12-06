using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class AuthenticationService
{
    private readonly MangopayTransport _transport;

    internal AuthenticationService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<RecipientAccessTokenResponse>> CreateAccessTokenRecipientAsync(CreateAnAccessTokenForTheRecipientsEmbeddedExperienceRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthenticationApi.CreateAccessTokenRecipient(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CheckoutAccessTokenResponse>> CreateAccessTokenCheckoutAsync(CreateAnAccessTokenForCheckoutSdkFeaturesRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthenticationApi.CreateAccessTokenCheckout(request, _transport.Headers(requestOptions), cancellationToken));
}
