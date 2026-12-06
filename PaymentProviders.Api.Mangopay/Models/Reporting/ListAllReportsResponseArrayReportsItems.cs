using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllReportsResponseArrayReportsItems
{
    [JsonProperty("Object (reports)")]
    public ListAllReportsResponseArrayReportsItemsObjectReports? ObjectReports { get; set; }
}
