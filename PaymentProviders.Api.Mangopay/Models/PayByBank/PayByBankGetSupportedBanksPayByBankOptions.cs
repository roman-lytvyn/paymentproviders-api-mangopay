using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>PayByBank.GetSupportedBanksPayByBankAsync</c>.</summary>
public class PayByBankGetSupportedBanksPayByBankOptions
{
    public string? CountryCodes { get; set; }

    public long? PerPage { get; set; }

    public long? Page { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("CountryCodes", CountryCodes)
            .Add("per_page", PerPage)
            .Add("page", Page)
            .Values;
}
