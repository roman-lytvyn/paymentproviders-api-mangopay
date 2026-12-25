using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayCardsApi
{
    [Get("/v2.01/cards/{cardId}")]
    Task<ApiResponse<ViewACardResponse>> GetCard(string cardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/cards/{cardId}")]
    Task<ApiResponse<DeactivateOrEditACardResponse>> DeactivateEditCard(string cardId, [Body] DeactivateOrEditACardRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/users/{userId}/cards")]
    Task<ApiResponse<ListCardsForAFingerprintResponse>> ListCardsUser(string userId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/cards/fingerprints/{fingerprint}")]
    Task<ApiResponse<ListCardsForAFingerprintResponse>> ListCardsFingerprint(string fingerprint, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
