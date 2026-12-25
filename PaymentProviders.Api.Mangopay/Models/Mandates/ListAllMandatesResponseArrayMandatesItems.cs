using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListAllMandatesResponseArrayMandatesItems
{
    [JsonProperty("Object (Mandate)")]
    public ListAllMandatesResponseArrayMandatesItemsObjectMandate? ObjectMandate { get; set; }
}
