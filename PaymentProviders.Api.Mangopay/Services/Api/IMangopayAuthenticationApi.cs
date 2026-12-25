using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayAuthenticationApi
{
    [Post("/v2.01/oauth/token/embedded/recipient")]
    Task<ApiResponse<RecipientAccessTokenResponse>> CreateAccessTokenRecipient([Body] CreateAnAccessTokenForTheRecipientsEmbeddedExperienceRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/oauth/token/embedded/checkout")]
    Task<ApiResponse<CheckoutAccessTokenResponse>> CreateAccessTokenCheckout([Body] CreateAnAccessTokenForCheckoutSdkFeaturesRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
