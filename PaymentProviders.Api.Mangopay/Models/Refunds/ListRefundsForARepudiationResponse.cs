using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListRefundsForARepudiationResponse
{
    [JsonProperty("Array (Refunds)")]
    public List<ListRefundsForARepudiationResponseArrayRefundsItems>? ArrayRefunds { get; set; }
}
