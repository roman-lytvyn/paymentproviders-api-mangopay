namespace PaymentProviders.Api.Mangopay;

/// <summary>Connection settings of a <see cref="MangopayApiClient"/>.</summary>
public class MangopayApiSettings
{
	/// <summary>The client id of the platform; it is also the account identifier that every call is made under.</summary>
	public string ClientId { get; set; } = null!;

	/// <summary>The API key of the platform, used to request the access token.</summary>
	public string ApiKey { get; set; } = null!;

	/// <summary>The environment to use; the sandbox when not set.</summary>
	public MangopayEnvironment Environment { get; set; } = MangopayEnvironment.Sandbox;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
