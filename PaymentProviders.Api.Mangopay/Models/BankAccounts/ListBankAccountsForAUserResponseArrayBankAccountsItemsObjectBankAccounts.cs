using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ListBankAccountsForAUserResponseArrayBankAccountsItemsObjectBankAccounts
{
    [JsonProperty("OwnerAddress")]
    public Address? OwnerAddress { get; set; }

    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("AccountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }

    [JsonProperty("ABA")]
    public string? ABA { get; set; }

    [JsonProperty("DepositAccountType")]
    public string? DepositAccountType { get; set; }

    [JsonProperty("InstitutionNumber")]
    public string? InstitutionNumber { get; set; }

    [JsonProperty("BranchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("SortCode")]
    public string? SortCode { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Active")]
    public bool? Active { get; set; }
}
