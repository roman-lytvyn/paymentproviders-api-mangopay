using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForATransferResponse
{
    [JsonProperty("Array (Refunds)")]
    public List<ListRefundsForATransferResponseArrayRefundsItems>? ArrayRefunds { get; set; }
}
