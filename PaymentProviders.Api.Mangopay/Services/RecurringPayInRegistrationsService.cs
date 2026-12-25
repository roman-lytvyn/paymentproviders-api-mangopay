using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class RecurringPayInRegistrationsService
{
    private readonly MangopayTransport _transport;

    internal RecurringPayInRegistrationsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<RecurringPayInRegistrationResponse>> CreateRecurringPayInRegistrationAsync(CreateARecurringPayInRegistrationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringPayInRegistrationsApi.CreateRecurringPayInRegistration(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecurringPayInRegistrationResponse>> GetRecurringPayInRegistrationAsync(string recurringPayinRegistrationId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringPayInRegistrationsApi.GetRecurringPayInRegistration(recurringPayinRegistrationId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecurringPayInRegistrationResponse>> UpdateRecurringPayInRegistrationAsync(string recurringPayinRegistrationId, UpdateARecurringPayInRegistrationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringPayInRegistrationsApi.UpdateRecurringPayInRegistration(recurringPayinRegistrationId, request, _transport.Headers(requestOptions), cancellationToken));
}
