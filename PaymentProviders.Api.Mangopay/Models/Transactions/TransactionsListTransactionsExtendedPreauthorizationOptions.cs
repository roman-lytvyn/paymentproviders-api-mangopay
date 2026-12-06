using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Transactions.ListTransactionsExtendedPreauthorizationAsync</c>.</summary>
public class TransactionsListTransactionsExtendedPreauthorizationOptions
{
    public string? Status { get; set; }

    public string? ResultCode { get; set; }

    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("Status", Status)
            .Add("ResultCode", ResultCode)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Values;
}
