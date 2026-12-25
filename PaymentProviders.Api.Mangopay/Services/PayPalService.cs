using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class PayPalService
{
    private readonly MangopayTransport _transport;

    internal PayPalService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<SubmitDataForAPayPalPayInResponse>> SubmitDataPayPalPayInAsync(SubmitDataForAPayPalPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayPalApi.SubmitDataPayPalPayIn(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ViewDataSubmittedForAPayPalPayInResponse>> GetDataPayPalPayInAsync(string dataCollectionId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayPalApi.GetDataPayPalPayIn(dataCollectionId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PayPalPayInResponse>> CreatePayPalPayInAsync(CreateAPayPalPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayPalApi.CreatePayPalPayIn(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<RecurringPayPalPayInResponse>> CreateRecurringPayPalPayInAsync(PaypalCreateRecurringPaypalPayinRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayPalApi.CreateRecurringPayPalPayIn(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PayPalExtendedPreauthorizationResponse>> CreatePayPalExtendedPreauthorizationAsync(CreateAPayPalPreauthorizationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayPalApi.CreatePayPalExtendedPreauthorization(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<AddTrackingInformationToAPayPalPayInResponse>> AddTrackingPayPalPayInAsync(string payInId, AddTrackingInformationToAPayPalPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayPalApi.AddTrackingPayPalPayIn(payInId, request, _transport.Headers(requestOptions), cancellationToken));
}
