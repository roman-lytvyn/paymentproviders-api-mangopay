using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferRequest
{
    [JsonProperty("AUD")]
    public LocalBankTransferAUDRequest? AUD { get; set; }

    [JsonProperty("CAD")]
    public LocalBankTransferCADRequest? CAD { get; set; }

    [JsonProperty("CHF")]
    public LocalBankTransferIBANRequest? CHF { get; set; }

    [JsonProperty("CZK")]
    public LocalBankTransferIBANRequest? CZK { get; set; }

    [JsonProperty("DKK")]
    public LocalBankTransferIBANRequest? DKK { get; set; }

    [JsonProperty("EUR")]
    public LocalBankTransferIBANRequest? EUR { get; set; }

    [JsonProperty("GBP")]
    public LocalBankTransferGBPRequest? GBP { get; set; }

    [JsonProperty("HKD")]
    public LocalBankTransferHKDRequest? HKD { get; set; }

    [JsonProperty("HUF")]
    public LocalBankTransferIBANRequest? HUF { get; set; }

    [JsonProperty("MXN")]
    public LocalBankTransferMXNRequest? MXN { get; set; }

    [JsonProperty("NOK")]
    public LocalBankTransferIBANRequest? NOK { get; set; }

    [JsonProperty("PLN")]
    public LocalBankTransferIBANRequest? PLN { get; set; }

    [JsonProperty("RON")]
    public LocalBankTransferIBANRequest? RON { get; set; }

    [JsonProperty("SEK")]
    public LocalBankTransferIBANRequest? SEK { get; set; }

    [JsonProperty("SGD")]
    public LocalBankTransferSGDRequest? SGD { get; set; }

    [JsonProperty("TRY")]
    public LocalBankTransferTRYRequest? TRY { get; set; }

    [JsonProperty("USD")]
    public LocalBankTransferUSDRequest? USD { get; set; }
}
