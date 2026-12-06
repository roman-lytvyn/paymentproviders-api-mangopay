using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayReportsApi
{
    [Post("/v2.01/reports/transactions")]
    Task<ApiResponse<CreateATransactionsReportResponse>> CreateTransactionsReport([Body] CreateATransactionsReportRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/reports/wallets")]
    Task<ApiResponse<CreateAWalletsReportResponse>> CreateWalletsReport([Body] CreateAWalletsReportRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/reports/{reportId}")]
    Task<ApiResponse<ReportResponseLegacy>> GetReportLegacy(string reportId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/reports")]
    Task<ApiResponse<ListAllReportsResponseLegacy>> ListReportsLegacy([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
