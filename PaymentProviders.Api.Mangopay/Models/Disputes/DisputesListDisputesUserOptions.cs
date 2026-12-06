using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Disputes.ListDisputesUserAsync</c>.</summary>
public class DisputesListDisputesUserOptions
{
    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    public string? Status { get; set; }

    public string? DisputeType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Add("Status", Status)
            .Add("DisputeType", DisputeType)
            .Values;
}
