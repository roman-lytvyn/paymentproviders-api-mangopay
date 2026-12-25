using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllReportsResponse
{
    [JsonProperty("Array (Reports)")]
    public List<ListAllReportsResponseArrayReportsItems>? ArrayReports { get; set; }
}
