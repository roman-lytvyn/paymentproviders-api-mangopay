using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayRecurringPayInRegistrationsApi
{
    [Post("/v2.01/recurringpayinregistrations")]
    Task<ApiResponse<RecurringPayInRegistrationResponse>> CreateRecurringPayInRegistration([Body] CreateARecurringPayInRegistrationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/recurringpayinregistrations/{recurringPayinRegistrationId}")]
    Task<ApiResponse<RecurringPayInRegistrationResponse>> GetRecurringPayInRegistration(string recurringPayinRegistrationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2.01/recurringpayinregistrations/{recurringPayinRegistrationId}")]
    Task<ApiResponse<RecurringPayInRegistrationResponse>> UpdateRecurringPayInRegistration(string recurringPayinRegistrationId, [Body] UpdateARecurringPayInRegistrationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
