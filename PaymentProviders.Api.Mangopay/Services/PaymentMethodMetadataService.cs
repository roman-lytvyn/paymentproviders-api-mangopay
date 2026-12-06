using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class PaymentMethodMetadataService
{
    private readonly MangopayTransport _transport;

    internal PaymentMethodMetadataService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<LookUpMetadataForAPaymentMethodResponse>> LookupPaymentMethodMetadataAsync(LookUpMetadataForAPaymentMethodRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodMetadataApi.LookupPaymentMethodMetadata(request, _transport.Headers(requestOptions), cancellationToken));
}
