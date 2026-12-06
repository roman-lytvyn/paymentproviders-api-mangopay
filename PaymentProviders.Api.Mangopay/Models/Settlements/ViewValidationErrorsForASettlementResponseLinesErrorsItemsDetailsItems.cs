using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewValidationErrorsForASettlementResponseLinesErrorsItemsDetailsItems
{
    [JsonProperty("Code")]
    public string? Code { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }
}
