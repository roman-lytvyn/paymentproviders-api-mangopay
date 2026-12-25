using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class QuotedConversionClientWalletsResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("QuoteId")]
    public string? QuoteId { get; set; }

    [JsonProperty("Type")]
    public string? Type { get; set; }

    [JsonProperty("Nature")]
    public string? Nature { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedWalletId")]
    public string? DebitedWalletId { get; set; }

    [JsonProperty("CreditedWalletId")]
    public string? CreditedWalletId { get; set; }

    [JsonProperty("DebitedFunds")]
    public QuotedConversionClientWalletsResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public QuotedConversionClientWalletsResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }

    [JsonProperty("ExecutionDate")]
    public long? ExecutionDate { get; set; }

    [JsonProperty("ConversionRateResponse")]
    public ConversionRateResponse? ConversionRateResponse { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }
}
