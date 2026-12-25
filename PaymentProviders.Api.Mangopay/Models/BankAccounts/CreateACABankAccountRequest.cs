using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateACABankAccountRequest
{
    [JsonProperty("OwnerAddress")]
    public AddressPlatformHeadquarters? OwnerAddress { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("InstitutionNumber")]
    public string? InstitutionNumber { get; set; }

    [JsonProperty("BranchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
