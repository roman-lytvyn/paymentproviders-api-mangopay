using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class MandateResponse
{
    [JsonProperty("Scheme")]
    public string? Scheme { get; set; }

    [JsonProperty("RecipientId")]
    public string? RecipientId { get; set; }

    [JsonProperty("BankAccountId")]
    public string? BankAccountId { get; set; }

    [JsonProperty("BankReference")]
    public string? BankReference { get; set; }

    [JsonProperty("Culture")]
    public string? Culture { get; set; }

    [JsonProperty("DocumentURL")]
    public string? DocumentURL { get; set; }

    [JsonProperty("ReturnURL")]
    public string? ReturnURL { get; set; }

    [JsonProperty("RedirectURL")]
    public string? RedirectURL { get; set; }

    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("ExecutionType")]
    public string? ExecutionType { get; set; }

    [JsonProperty("MandateType")]
    public string? MandateType { get; set; }

    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("ResultCode")]
    public string? ResultCode { get; set; }

    [JsonProperty("ResultMessage")]
    public string? ResultMessage { get; set; }
}
