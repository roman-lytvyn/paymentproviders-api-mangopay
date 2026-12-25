using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAnIntentSplitRequest
{
    [JsonProperty("Splits")]
    public List<CreateAnIntentSplitRequestSplitsItems>? Splits { get; set; }
}
