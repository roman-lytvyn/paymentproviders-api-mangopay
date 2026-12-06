using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class BeforeDateAfterDateType
{
    [JsonProperty("BeforeDate")]
    public long? BeforeDate { get; set; }

    [JsonProperty("AfterDate")]
    public long? AfterDate { get; set; }

    [JsonProperty("Type")]
    public List<string>? Type { get; set; }

    [JsonProperty("ResultCode")]
    public List<string>? ResultCode { get; set; }

    [JsonProperty("Status")]
    public List<string>? Status { get; set; }

    [JsonProperty("Nature")]
    public List<string>? Nature { get; set; }

    [JsonProperty("WalletId")]
    public string? WalletId { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("MinDebitedFundsAmount")]
    public long? MinDebitedFundsAmount { get; set; }

    [JsonProperty("MinDebitedFundsCurrency")]
    public string? MinDebitedFundsCurrency { get; set; }

    [JsonProperty("MaxDebitedFundsAmount")]
    public long? MaxDebitedFundsAmount { get; set; }

    [JsonProperty("MaxDebitedFundsCurrency")]
    public string? MaxDebitedFundsCurrency { get; set; }

    [JsonProperty("MinFeesAmount")]
    public long? MinFeesAmount { get; set; }

    [JsonProperty("MinFeesCurrency")]
    public string? MinFeesCurrency { get; set; }

    [JsonProperty("MaxFeesAmount")]
    public long? MaxFeesAmount { get; set; }

    [JsonProperty("MaxFeesCurrency")]
    public string? MaxFeesCurrency { get; set; }
}
