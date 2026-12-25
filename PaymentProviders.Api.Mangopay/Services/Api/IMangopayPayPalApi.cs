using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayPayPalApi
{
    [Post("/v2.01/payins/payment-methods/paypal/data-collection")]
    Task<ApiResponse<SubmitDataForAPayPalPayInResponse>> SubmitDataPayPalPayIn([Body] SubmitDataForAPayPalPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/payins/payment-methods/paypal/data-collection/{dataCollectionId}")]
    Task<ApiResponse<ViewDataSubmittedForAPayPalPayInResponse>> GetDataPayPalPayIn(string dataCollectionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/payment-methods/paypal")]
    Task<ApiResponse<PayPalPayInResponse>> CreatePayPalPayIn([Body] CreateAPayPalPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/payment-methods/paypal/recurring")]
    Task<ApiResponse<RecurringPayPalPayInResponse>> CreateRecurringPayPalPayIn([Body] PaypalCreateRecurringPaypalPayinRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/extended-preauthorizations/payment-methods/paypal")]
    Task<ApiResponse<PayPalExtendedPreauthorizationResponse>> CreatePayPalExtendedPreauthorization([Body] CreateAPayPalPreauthorizationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/payins/{payInId}/trackings")]
    Task<ApiResponse<AddTrackingInformationToAPayPalPayInResponse>> AddTrackingPayPalPayIn(string payInId, [Body] AddTrackingInformationToAPayPalPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
