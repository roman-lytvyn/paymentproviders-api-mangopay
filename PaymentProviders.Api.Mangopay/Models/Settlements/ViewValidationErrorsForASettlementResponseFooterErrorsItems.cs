using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewValidationErrorsForASettlementResponseFooterErrorsItems
{
    [JsonProperty("FooterName")]
    public string? FooterName { get; set; }

    [JsonProperty("Code")]
    public string? Code { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }
}
