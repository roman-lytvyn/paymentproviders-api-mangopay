using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateAQuoteRequest
{
    [JsonProperty("DebitedFunds")]
    public CreateAQuoteRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("CreditedFunds")]
    public CreateAQuoteRequestCreditedFunds? CreditedFunds { get; set; }

    [JsonProperty("Fees")]
    public QuoteFeesRequest? Fees { get; set; }

    [JsonProperty("UserMargin")]
    public QuoteUserMarginRequest? UserMargin { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("Duration")]
    public long? Duration { get; set; }
}
