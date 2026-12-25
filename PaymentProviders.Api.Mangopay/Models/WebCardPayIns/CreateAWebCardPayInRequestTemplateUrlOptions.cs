using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAWebCardPayInRequestTemplateUrlOptions
{
    [JsonProperty("PAYLINEV2")]
    public string? PAYLINEV2 { get; set; }
}
