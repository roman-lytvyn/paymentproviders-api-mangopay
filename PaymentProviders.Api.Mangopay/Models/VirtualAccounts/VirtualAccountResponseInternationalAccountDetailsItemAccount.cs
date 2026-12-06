using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class VirtualAccountResponseInternationalAccountDetailsItemAccount
{
    [JsonProperty("Iban")]
    public string? Iban { get; set; }

    [JsonProperty("Bic")]
    public string? Bic { get; set; }

    [JsonProperty("BCNumber")]
    public string? BCNumber { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }
}
