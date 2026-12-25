using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class BizumService
{
    private readonly MangopayTransport _transport;

    internal BizumService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<BizumPayInResponse>> CreateBizumPayInAsync(CreateABizumPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BizumApi.CreateBizumPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
