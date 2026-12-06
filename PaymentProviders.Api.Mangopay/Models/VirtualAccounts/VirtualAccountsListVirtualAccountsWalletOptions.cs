using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>VirtualAccounts.ListVirtualAccountsWalletAsync</c>.</summary>
public class VirtualAccountsListVirtualAccountsWalletOptions
{
    public long? Page { get; set; }

    public long? PerPage { get; set; }

    public string? Sort { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("page", Page)
            .Add("per_page", PerPage)
            .Add("Sort", Sort)
            .Values;
}
