using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Services;

public sealed partial class ReportsService
{
    private readonly MangopayTransport _transport;

    internal ReportsService(MangopayTransport transport) => _transport = transport;

    public Task<MangopayResponse<CreateATransactionsReportResponse>> CreateTransactionsReportAsync(CreateATransactionsReportRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.CreateTransactionsReport(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<CreateAWalletsReportResponse>> CreateWalletsReportAsync(CreateAWalletsReportRequest? request = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.CreateWalletsReport(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ReportResponseLegacy>> GetReportLegacyAsync(string reportId, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.GetReportLegacy(reportId, _transport.Headers(requestOptions), cancellationToken));

    public Task<MangopayResponse<ListAllReportsResponseLegacy>> ListReportsLegacyAsync(ReportsListReportsLegacyOptions? options = null, MangopayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.ListReportsLegacy(MangopayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
