using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAnIntentResponseCancelsItems
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Amount")]
    public long? Amount { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("LineItems")]
    public List<ViewAnIntentResponseCancelsItemsLineItemsItems>? LineItems { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }
}
