using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForAPayInResponse
{
    [JsonProperty("Array (Refunds)")]
    public List<ListRefundsForAPayInResponseArrayRefundsItems>? ArrayRefunds { get; set; }
}
