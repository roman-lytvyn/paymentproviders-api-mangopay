using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class DataFormatFieldAllowedValues
{
    [JsonProperty("AllowedValues")]
    public List<string>? AllowedValues { get; set; }

    [JsonProperty("Required")]
    public bool? Required { get; set; }

    [JsonProperty("MaxLength")]
    public long? MaxLength { get; set; }

    [JsonProperty("MinLength")]
    public long? MinLength { get; set; }

    [JsonProperty("Pattern")]
    public string? Pattern { get; set; }

    [JsonProperty("Label")]
    public string? Label { get; set; }

    [JsonProperty("EndUserDisplay")]
    public string? EndUserDisplay { get; set; }
}
