using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllReportsResponseLegacy
{
    [JsonProperty("Array (Reports)")]
    public List<ListAllReportsResponseLegacyArrayReportsItems>? ArrayReports { get; set; }
}
