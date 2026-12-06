using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SubmitDataForAPayPalPayInResponse
{
    [JsonProperty("DataCollectionId")]
    public string? DataCollectionId { get; set; }
}
