using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewAPayInResponseDebitedBankAccount
{
    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }
}
