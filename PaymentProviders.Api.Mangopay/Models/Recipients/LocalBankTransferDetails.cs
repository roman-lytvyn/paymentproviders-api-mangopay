using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class LocalBankTransferDetails
{
    [JsonProperty("AUD")]
    public LocalBankTransferAUD? AUD { get; set; }

    [JsonProperty("CAD")]
    public LocalBankTransferCAD? CAD { get; set; }

    [JsonProperty("CHF")]
    public LocalBankTransferIBAN? CHF { get; set; }

    [JsonProperty("CZK")]
    public LocalBankTransferIBAN? CZK { get; set; }

    [JsonProperty("DKK")]
    public LocalBankTransferIBAN? DKK { get; set; }

    [JsonProperty("EUR")]
    public LocalBankTransferIBAN? EUR { get; set; }

    [JsonProperty("GBP")]
    public LocalBankTransferGBP? GBP { get; set; }

    [JsonProperty("HKD")]
    public LocalBankTransferHKD? HKD { get; set; }

    [JsonProperty("HUF")]
    public LocalBankTransferIBAN? HUF { get; set; }

    [JsonProperty("MXN")]
    public LocalBankTransferMXN? MXN { get; set; }

    [JsonProperty("NOK")]
    public LocalBankTransferIBAN? NOK { get; set; }

    [JsonProperty("PLN")]
    public LocalBankTransferIBAN? PLN { get; set; }

    [JsonProperty("RON")]
    public LocalBankTransferIBAN? RON { get; set; }

    [JsonProperty("SEK")]
    public LocalBankTransferIBAN? SEK { get; set; }

    [JsonProperty("SGD")]
    public LocalBankTransferSGD? SGD { get; set; }

    [JsonProperty("TRY")]
    public LocalBankTransferTRY? TRY { get; set; }

    [JsonProperty("USD")]
    public LocalBankTransferUSD? USD { get; set; }
}
