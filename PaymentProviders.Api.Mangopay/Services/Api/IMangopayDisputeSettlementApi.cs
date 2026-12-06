using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayDisputeSettlementApi
{
    [Post("/v2.01/repudiations/{repudiationId}/settlementtransfer")]
    Task<ApiResponse<SettlementTransferResponse>> CreateSettlementTransfer(string repudiationId, [Body] CreateASettlementTransferRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/settlements/{settlementId}")]
    Task<ApiResponse<SettlementTransferResponse>> GetSettlementTransfer(string settlementId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/clients/payins/bankwire/direct")]
    Task<ApiResponse<CreateABankWirePayInToTheRepudiationWalletResponse>> CreateBankWirePayInToRepudiationWallet([Body] CreateABankWirePayInToTheRepudiationWalletRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
