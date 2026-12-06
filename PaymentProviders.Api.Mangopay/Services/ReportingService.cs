using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ReportingService
{
    private readonly MangopayTransport _transport;

    internal ReportingService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<ListAllReportsResponse>> ListReportsAsync(ReportingListReportsOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportingApi.ListReports(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAReportResponse>> CreateReportAsync(CreateAReportRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportingApi.CreateReport(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ReportResponse>> GetReportAsync(string reportingId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportingApi.GetReport(reportingId, _transport.Headers(requestOptions), cancellationToken));
}
