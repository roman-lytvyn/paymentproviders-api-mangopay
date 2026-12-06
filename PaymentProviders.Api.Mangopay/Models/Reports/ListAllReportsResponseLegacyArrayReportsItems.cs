using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllReportsResponseLegacyArrayReportsItems
{
    [JsonProperty("Object (Reports)")]
    public ListAllReportsResponseLegacyArrayReportsItemsObjectReports? ObjectReports { get; set; }
}
