using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateARefundForAPayInRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateARefundForAPayInRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateARefundForAPayInRequestFees? Fees { get; set; }

    [JsonProperty("StatementDescriptor")]
    public string? StatementDescriptor { get; set; }
}
