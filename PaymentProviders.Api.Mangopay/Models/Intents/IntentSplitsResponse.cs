using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class IntentSplitsResponse
{
    [JsonProperty("Splits")]
    public List<IntentSplitsResponseSplitsItems>? Splits { get; set; }
}
