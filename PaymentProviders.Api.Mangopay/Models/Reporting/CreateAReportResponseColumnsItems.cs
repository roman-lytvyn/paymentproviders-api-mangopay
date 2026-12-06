using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAReportResponseColumnsItems
{
    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("IsDefault")]
    public bool? IsDefault { get; set; }
}
