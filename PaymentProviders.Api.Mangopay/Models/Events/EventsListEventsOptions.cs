using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Events.ListEventsAsync</c>.</summary>
public class EventsListEventsOptions
{
    public long? BeforeDate { get; set; }

    public long? AfterDate { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("BeforeDate", BeforeDate)
            .Add("AfterDate", AfterDate)
            .Values;
}
