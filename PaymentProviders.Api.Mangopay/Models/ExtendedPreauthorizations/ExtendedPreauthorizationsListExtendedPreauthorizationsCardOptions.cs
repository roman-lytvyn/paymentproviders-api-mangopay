using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>ExtendedPreauthorizations.ListExtendedPreauthorizationsCardAsync</c>.</summary>
public class ExtendedPreauthorizationsListExtendedPreauthorizationsCardOptions
{
    public string? ResultCode { get; set; }

    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("ResultCode", ResultCode)
            .Add("Status", Status)
            .Values;
}
