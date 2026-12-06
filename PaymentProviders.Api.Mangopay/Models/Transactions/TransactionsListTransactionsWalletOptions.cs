using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Transactions.ListTransactionsWalletAsync</c>.</summary>
public class TransactionsListTransactionsWalletOptions
{
    public string? ScaContext { get; set; }

    public string? Sort { get; set; }

    public long? PerPage { get; set; }

    public long? Page { get; set; }

    public string? Status { get; set; }

    public string? ResultCode { get; set; }

    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    public string? Type { get; set; }

    public string? Nature { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("ScaContext", ScaContext)
            .Add("Sort", Sort)
            .Add("per_page", PerPage)
            .Add("page", Page)
            .Add("Status", Status)
            .Add("ResultCode", ResultCode)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Add("Type", Type)
            .Add("Nature", Nature)
            .Values;
}
