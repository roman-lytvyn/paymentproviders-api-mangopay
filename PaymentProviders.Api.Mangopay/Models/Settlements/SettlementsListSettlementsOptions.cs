using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Settlements.ListSettlementsAsync</c>.</summary>
public class SettlementsListSettlementsOptions
{
    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    public string? Status { get; set; }

    public string? ExternalProviderName { get; set; }

    public string? Currency { get; set; }

    public long? Page { get; set; }

    public long? PerPage { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Add("Status", Status)
            .Add("ExternalProviderName", ExternalProviderName)
            .Add("Currency", Currency)
            .Add("page", Page)
            .Add("per_page", PerPage)
            .Values;
}
