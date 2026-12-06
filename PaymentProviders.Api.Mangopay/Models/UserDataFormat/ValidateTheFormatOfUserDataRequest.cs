using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ValidateTheFormatOfUserDataRequest
{
    [JsonProperty("CompanyNumber")]
    public ValidateTheFormatOfUserDataRequestCompanyNumber? CompanyNumber { get; set; }
}
