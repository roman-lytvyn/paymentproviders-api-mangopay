using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class UserEmoneyService
{
    private readonly MangopayTransport _transport;

    internal UserEmoneyService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewUserEMoneyResponse>> GetUserEmoneyAsync(string userId, string year, string month, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UserEmoneyApi.GetUserEmoney(userId, year, month, _transport.Headers(requestOptions), cancellationToken));
}
