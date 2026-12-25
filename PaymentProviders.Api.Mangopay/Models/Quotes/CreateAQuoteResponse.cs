using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAQuoteResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ExpirationDate")]
    public long? ExpirationDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateAQuoteResponseDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public CreateAQuoteResponseCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public FeesConversionResponse? Fees { get; set; }

    [JsonProperty("RequestedFees")]
    public RequestedFeesConversion? RequestedFees { get; set; }

    [JsonProperty("ConversionRateResponse")]
    public ConversionRateResponse? ConversionRateResponse { get; set; }

    [JsonProperty("MarginsResponse")]
    public MarginsResponse? MarginsResponse { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("Duration")]
    public long? Duration { get; set; }
}
