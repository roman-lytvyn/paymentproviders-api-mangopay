using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AddressRecipientSchema
{
    [JsonProperty("AddressLine1")]
    public DataFormatField? AddressLine1 { get; set; }

    [JsonProperty("AddressLine2")]
    public DataFormatField? AddressLine2 { get; set; }

    [JsonProperty("City")]
    public DataFormatField? City { get; set; }

    [JsonProperty("Country")]
    public DataFormatField? Country { get; set; }

    [JsonProperty("Region")]
    public DataFormatField? Region { get; set; }

    [JsonProperty("PostalCode")]
    public DataFormatField? PostalCode { get; set; }
}
