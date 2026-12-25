using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllMandatesResponse
{
    [JsonProperty("Array (Mandates)")]
    public List<ListAllMandatesResponseArrayMandatesItems>? ArrayMandates { get; set; }
}
