using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewValidationErrorsForASettlementResponseLinesErrorsItems
{
    [JsonProperty("ExternalProviderReference")]
    public string? ExternalProviderReference { get; set; }

    [JsonProperty("ExternalTransactionType")]
    public string? ExternalTransactionType { get; set; }

    [JsonProperty("Details")]
    public List<ViewValidationErrorsForASettlementResponseLinesErrorsItemsDetailsItems>? Details { get; set; }
}
