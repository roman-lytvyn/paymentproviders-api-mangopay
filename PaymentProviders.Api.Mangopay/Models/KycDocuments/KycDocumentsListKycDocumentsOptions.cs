using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>KycDocuments.ListKycDocumentsAsync</c>.</summary>
public class KycDocumentsListKycDocumentsOptions
{
    public string? Status { get; set; }

    public string? Type { get; set; }

    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("Status", Status)
            .Add("Type", Type)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Values;
}
