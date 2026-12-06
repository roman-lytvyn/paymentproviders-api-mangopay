using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAGBBankAccountRequest
{
    [JsonProperty("OwnerAddress")]
    public AddressPlatformHeadquarters? OwnerAddress { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("SortCode")]
    public string? SortCode { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
