using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewABankingAliasForAWalletResponseArrayBankingAliasItemsObjectBankingAlias
{
    [JsonProperty("OwnerName")]
    public string? OwnerName { get; set; }

    [JsonProperty("IBAN")]
    public string? IBAN { get; set; }

    [JsonProperty("BIC")]
    public string? BIC { get; set; }

    [JsonProperty("VirtualAccountPurpose")]
    public string? VirtualAccountPurpose { get; set; }

    [JsonProperty("LocalAccountDetails")]
    public SortCodeAccountNumber? LocalAccountDetails { get; set; }

    [JsonProperty("CreditedUserId")]
    public string? CreditedUserId { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Active")]
    public bool? Active { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("WalletId")]
    public string? WalletId { get; set; }
}
