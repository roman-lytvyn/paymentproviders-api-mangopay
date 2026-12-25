using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Settlements.GetSettlementValidationsAsync</c>.</summary>
public class SettlementsGetSettlementValidationsOptions
{
    public long? Page { get; set; }

    public long? PerPage { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("page", Page)
            .Add("per_page", PerPage)
            .Values;
}
