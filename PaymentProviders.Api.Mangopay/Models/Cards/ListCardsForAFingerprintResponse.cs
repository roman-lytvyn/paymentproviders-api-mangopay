using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListCardsForAFingerprintResponse
{
    [JsonProperty("Array (Cards)")]
    public List<ListCardsForAFingerprintResponseArrayCardsItems>? ArrayCards { get; set; }
}
