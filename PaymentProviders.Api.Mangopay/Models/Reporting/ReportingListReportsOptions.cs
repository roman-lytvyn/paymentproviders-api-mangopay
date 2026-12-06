using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Reporting.ListReportsAsync</c>.</summary>
public class ReportingListReportsOptions
{
    public string? Status { get; set; }

    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    public long? PerPage { get; set; }

    public long? Page { get; set; }

    public string? Sort { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("Status", Status)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Add("per_page", PerPage)
            .Add("page", Page)
            .Add("Sort", Sort)
            .Values;
}
