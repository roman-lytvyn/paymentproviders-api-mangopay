using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class UserDataFormatService
{
    private readonly MangopayTransport _transport;

    internal UserDataFormatService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ValidateTheFormatOfUserDataResponse>> ValidateUserDataFormatAsync(ValidateTheFormatOfUserDataRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UserDataFormatApi.ValidateUserDataFormat(request, _transport.Headers(requestOptions), cancellationToken));
}
