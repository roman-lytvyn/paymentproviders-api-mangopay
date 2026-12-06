using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForAPayoutResponse
{
    [JsonProperty("Array (Refunds)")]
    public List<ListRefundsForAPayoutResponseArrayRefundsItems>? ArrayRefunds { get; set; }
}
