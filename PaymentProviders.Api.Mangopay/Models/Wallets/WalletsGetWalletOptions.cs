using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Wallets.GetWalletAsync</c>.</summary>
public class WalletsGetWalletOptions
{
    public string? ScaContext { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("ScaContext", ScaContext)
            .Values;
}
