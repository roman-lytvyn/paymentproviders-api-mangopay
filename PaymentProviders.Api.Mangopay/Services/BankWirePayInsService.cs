using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class BankWirePayInsService
{
    private readonly MangopayTransport _transport;

    internal BankWirePayInsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse> SimulateExecutionBankWirePayInAsync(string payInId, SimulateExecutionBankWirePayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.BankWirePayInsApi.SimulateExecutionBankWirePayIn(payInId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse> SimulateBankWireFundingNotificationAsync(SimulateBankWireFundingNotificationRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.BankWirePayInsApi.SimulateBankWireFundingNotification(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<BankWirePayInResponse>> CreateBankWirePayInAsync(CreateABankWirePayInRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankWirePayInsApi.CreateBankWirePayIn(request, _transport.Headers(requestOptions), cancellationToken));
}
