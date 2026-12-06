using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class DisputeSettlementService
{
    private readonly MangopayTransport _transport;

    internal DisputeSettlementService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<SettlementTransferResponse>> CreateSettlementTransferAsync(string repudiationId, CreateASettlementTransferRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeSettlementApi.CreateSettlementTransfer(repudiationId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<SettlementTransferResponse>> GetSettlementTransferAsync(string settlementId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeSettlementApi.GetSettlementTransfer(settlementId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateABankWirePayInToTheRepudiationWalletResponse>> CreateBankWirePayInToRepudiationWalletAsync(CreateABankWirePayInToTheRepudiationWalletRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputeSettlementApi.CreateBankWirePayInToRepudiationWallet(request, _transport.Headers(requestOptions), cancellationToken));
}
