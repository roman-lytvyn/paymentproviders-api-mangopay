using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Cards.ListCardsUserAsync</c>.</summary>
public class CardsListCardsUserOptions
{
    public bool? Active { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("Active", Active)
            .Values;
}
