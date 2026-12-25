using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopaySettlementsApi
{
    [Get("/v3.0/payins/intents/settlements")]
    Task<ApiResponse<List<SettlementResponse>>> ListSettlements([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/settlements")]
    Task<ApiResponse<SettlementFileUploadResponse>> CreateSettlement([Body] CreateASettlementAndGenerateASecureURLForFileUploadRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3.0/payins/intents/settlements/{settlementId}")]
    Task<ApiResponse<SettlementResponse>> GetSettlement(string settlementId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v3.0/payins/intents/settlements/{settlementId}")]
    Task<ApiResponse<SettlementFileUploadResponse>> UpdateSettlement(string settlementId, [Body] CreateASettlementAndGenerateASecureURLForFileUploadRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3.0/payins/intents/settlements/{settlementId}/cancel")]
    Task<ApiResponse<SettlementResponse>> CancelSettlement(string settlementId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3.0/payins/intents/settlements/{settlementId}/validations")]
    Task<ApiResponse<ViewValidationErrorsForASettlementResponse>> GetSettlementValidations(string settlementId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
