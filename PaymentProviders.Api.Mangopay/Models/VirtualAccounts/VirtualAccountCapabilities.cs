using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountCapabilities
{
    [JsonProperty("LocalPayinAvailable")]
    public bool? LocalPayinAvailable { get; set; }

    [JsonProperty("InternationalPayinAvailable")]
    public bool? InternationalPayinAvailable { get; set; }

    [JsonProperty("Currencies")]
    public List<string>? Currencies { get; set; }
}
