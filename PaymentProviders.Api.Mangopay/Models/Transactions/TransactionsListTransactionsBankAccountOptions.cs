using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Transactions.ListTransactionsBankAccountAsync</c>.</summary>
public class TransactionsListTransactionsBankAccountOptions
{
    public string? Status { get; set; }

    public string? ResultCode { get; set; }

    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    public string? Type { get; set; }

    public string? Nature { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("Status", Status)
            .Add("ResultCode", ResultCode)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Add("Type", Type)
            .Add("Nature", Nature)
            .Values;
}
