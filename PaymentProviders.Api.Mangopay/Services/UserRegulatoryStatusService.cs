using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class UserRegulatoryStatusService
{
    private readonly MangopayTransport _transport;

    internal UserRegulatoryStatusService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<UserRegulatoryStatusResponse>> GetUserRegulatoryStatusAsync(string userId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UserRegulatoryStatusApi.GetUserRegulatoryStatus(userId, _transport.Headers(requestOptions), cancellationToken));
}
