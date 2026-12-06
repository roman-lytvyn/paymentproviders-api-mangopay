using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class AddTrackingInformationToAPayPalPayInResponseShipping
{
    [JsonProperty("FirstName")]
    public string? FirstName { get; set; }

    [JsonProperty("LastName")]
    public string? LastName { get; set; }

    [JsonProperty("Address")]
    public Address? Address { get; set; }
}
