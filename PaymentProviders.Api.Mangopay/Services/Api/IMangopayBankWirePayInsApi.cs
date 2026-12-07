using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayBankWirePayInsApi
{
    [Post("/v2.01/simulation/payins/bankwire/{payInId}")]
    Task<ApiResponse<Dictionary<string, dynamic>>> SimulateExecutionBankWirePayIn(string payInId, [Body] SimulateExecutionBankWirePayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/simulation/payins/bankwire/funding")]
    Task<ApiResponse<Dictionary<string, dynamic>>> SimulateBankWireFundingNotification([Body] SimulateBankWireFundingNotificationRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/bankwire/direct")]
    Task<ApiResponse<BankWirePayInResponse>> CreateBankWirePayIn([Body] CreateABankWirePayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
