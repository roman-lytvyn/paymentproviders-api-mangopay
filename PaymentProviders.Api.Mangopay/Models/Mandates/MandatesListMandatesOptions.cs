using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Mandates.ListMandatesAsync</c>.</summary>
public class MandatesListMandatesOptions
{
    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Values;
}
