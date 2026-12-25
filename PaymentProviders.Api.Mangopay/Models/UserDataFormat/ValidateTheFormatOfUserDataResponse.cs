using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ValidateTheFormatOfUserDataResponse
{
    [JsonProperty("CompanyNumber")]
    public ValidateTheFormatOfUserDataResponseCompanyNumber? CompanyNumber { get; set; }
}
