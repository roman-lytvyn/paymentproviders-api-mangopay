using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Wallets.ListWalletsUserAsync</c>.</summary>
public class WalletsListWalletsUserOptions
{
    public string? ScaContext { get; set; }

    public long? PerPage { get; set; }

    public long? Page { get; set; }

    public string? Sort { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("ScaContext", ScaContext)
            .Add("per_page", PerPage)
            .Add("page", Page)
            .Add("Sort", Sort)
            .Values;
}
