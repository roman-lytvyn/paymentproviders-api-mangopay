using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ConversionsService
{
    private readonly MangopayTransport _transport;

    internal ConversionsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CreateAQuotedConversionBetweenUserWalletsResponse>> CreateQuotedConversionUserWalletsAsync(CreateAQuotedConversionBetweenUserWalletsRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionsApi.CreateQuotedConversionUserWallets(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAnInstantConversionBetweenUserWalletsResponse>> CreateInstantConversionUserWalletsAsync(CreateAnInstantConversionBetweenUserWalletsRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionsApi.CreateInstantConversionUserWallets(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<QuotedConversionClientWalletsResponse>> CreateQuotedConversionClientWalletsAsync(CreateAQuotedConversionBetweenClientWalletsRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionsApi.CreateQuotedConversionClientWallets(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<InstantConversionClientWalletsResponse>> CreateInstantConversionClientWalletsAsync(CreateAnInstantConversionBetweenClientWalletsRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionsApi.CreateInstantConversionClientWallets(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ConversionResponse>> GetConversionAsync(string conversionId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ConversionsApi.GetConversion(conversionId, _transport.Headers(requestOptions), cancellationToken));
}
