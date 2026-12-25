using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountAvailabilityItem
{
    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Available")]
    public bool? Available { get; set; }

    [JsonProperty("Currencies")]
    public List<string>? Currencies { get; set; }
}
