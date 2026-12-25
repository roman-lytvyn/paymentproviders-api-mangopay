using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class PayByBankService
{
    private readonly MangopayTransport _transport;

    internal PayByBankService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ViewSupportedBanksForPayByBankResponse>> GetSupportedBanksPayByBankAsync(PayByBankGetSupportedBanksPayByBankOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayByBankApi.GetSupportedBanksPayByBank(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<PayByBankPayInResponse>> CreatePayByBankPayInAsync(CreateAPayByBankPayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayByBankApi.CreatePayByBankPayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
