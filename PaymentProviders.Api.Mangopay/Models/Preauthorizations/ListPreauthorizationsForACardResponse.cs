using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListPreauthorizationsForACardResponse
{
    [JsonProperty("Array (Preauthorizations)")]
    public List<ListPreauthorizationsForACardResponseArrayPreauthorizationsItems>? ArrayPreauthorizations { get; set; }
}
