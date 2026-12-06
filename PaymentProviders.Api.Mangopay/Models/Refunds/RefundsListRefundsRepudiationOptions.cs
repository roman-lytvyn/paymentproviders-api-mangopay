using System.Collections.Generic;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay.Models;

/// <summary>Optional query parameters of <c>Refunds.ListRefundsRepudiationAsync</c>.</summary>
public class RefundsListRefundsRepudiationOptions
{
    public string? Status { get; set; }

    public string? ResultCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        MangopayQuery.From(null)
            .Add("Status", Status)
            .Add("ResultCode", ResultCode)
            .Values;
}
