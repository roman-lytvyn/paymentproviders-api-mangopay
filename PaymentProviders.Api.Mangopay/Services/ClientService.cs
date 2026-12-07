using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ClientService
{
    private readonly MangopayTransport _transport;

    internal ClientService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ClientResponse>> GetClientAsync(MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ClientApi.GetClient(_transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<UpdateAClientResponse>> UpdateClientAsync(UpdateAClientRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ClientApi.UpdateClient(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<Dictionary<string, dynamic>>> UploadClientLogoAsync(UploadAClientLogoRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ClientApi.UploadClientLogo(request, _transport.Headers(requestOptions), cancellationToken));
}
