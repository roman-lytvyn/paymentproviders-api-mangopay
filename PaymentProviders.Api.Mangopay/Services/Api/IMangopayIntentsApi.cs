using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayIntentsApi
{
    [Get("/v3.0/payins/intents/external-providers")]
    Task<ApiResponse<List<string>>> ListIntentExternalProviders([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3.0/payins/intents")]
    Task<ApiResponse<List<ListAllIntentsResponseItems>>> ListIntents([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents")]
    Task<ApiResponse<IntentResponse>> CreateIntent([Body] CreateAnIntentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/cancel")]
    Task<ApiResponse<CancelAnIntentResponse>> CancelIntent(string intentId, [Body] CancelAnIntentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/captures")]
    Task<ApiResponse<IntentCaptureResponse>> CreateIntentCapture(string intentId, [Body] CreateAnIntentCaptureRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/refunds")]
    Task<ApiResponse<IntentRefundResponse>> CreateIntentRefund(string intentId, [Body] CreateAnIntentRefundRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/refunds/{refundId}/reverse")]
    Task<ApiResponse<IntentRefundResponse>> ReverseIntentRefund(string intentId, string refundId, [Body] CreateAnIntentRefundRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/capture/{captureId}/disputes")]
    Task<ApiResponse<IntentDisputeResponse>> CreateIntentDispute(string intentId, string captureId, [Body] CreateAnIntentDisputeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v3.0/payins/intents/{intentId}/capture/{captureId}/disputes/{disputeId}/decision")]
    Task<ApiResponse<UpdateAnIntentDisputeResponse>> UpdateIntentDispute(string intentId, string captureId, string disputeId, [Body] UpdateAnIntentDisputeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3.0/payins/intents/{intentId}")]
    Task<ApiResponse<ViewAnIntentResponse>> GetIntent(string intentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/splits")]
    Task<ApiResponse<IntentSplitsResponse>> CreateIntentSplit(string intentId, [Body] CreateAnIntentSplitRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3.0/payins/intents/{intentId}/splits/{splitId}")]
    Task<ApiResponse<IntentSplitResponse>> GetIntentSplit(string intentId, string splitId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v3.0/payins/intents/{intentId}/splits/{splitId}")]
    Task<ApiResponse<IntentSplitsResponse>> UpdateIntentSplit(string intentId, string splitId, [Body] CreateAnIntentSplitRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/splits/{splitId}/execute")]
    Task<ApiResponse<IntentSplitResponse>> ExecuteIntentSplit(string intentId, string splitId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/{intentId}/splits/{splitId}/reverse")]
    Task<ApiResponse<IntentSplitResponse>> ReverseIntentSplit(string intentId, string splitId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3.0/payins/intents/splits")]
    Task<ApiResponse<List<ListAllSplitsResponseItems>>> ListIntentSplits([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
