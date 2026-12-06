using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAPayPalPayInRequestShipping
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Address")]
    public AddressSubPropsRequired? Address { get; set; }
}
