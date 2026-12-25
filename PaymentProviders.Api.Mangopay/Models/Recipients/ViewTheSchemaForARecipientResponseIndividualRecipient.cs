using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewTheSchemaForARecipientResponseIndividualRecipient
{
    [JsonProperty("FirstName")]
    public DataFormatField? FirstName { get; set; }

    [JsonProperty("LastName")]
    public DataFormatField? LastName { get; set; }

    [JsonProperty("Address")]
    public AddressRecipientSchema? Address { get; set; }
}
