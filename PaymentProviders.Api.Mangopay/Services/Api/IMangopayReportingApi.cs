using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayReportingApi
{
    [Get("/v2.01/reporting/reports")]
    Task<ApiResponse<ListAllReportsResponse>> ListReports([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/reporting/reports")]
    Task<ApiResponse<CreateAReportResponse>> CreateReport([Body] CreateAReportRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/reporting/reports/{reportingId}")]
    Task<ApiResponse<ReportResponse>> GetReport(string reportingId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
