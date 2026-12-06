using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>ExtendedPreauthorizations.ListExtendedPreauthorizationsUserAsync</c>.</summary>
public class ExtendedPreauthorizationsListExtendedPreauthorizationsUserOptions
{
    public string? ResultCode { get; set; }

    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("ResultCode", ResultCode)
            .Add("Status", Status)
            .Values;
}
