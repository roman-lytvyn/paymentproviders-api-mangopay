using PaymentProviders.Api.Core;
using PaymentProviders.Api.Mangopay.Auth;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay;

/// <summary>
/// Entry point of the Mangopay API. Each resource is a property with its operations; every call
/// returns a <see cref="MangopayResponse{T}"/> and never throws for API errors. Create it once and share it:
/// it keeps the access token and renews it before it expires. The client id is added to every path for you.
/// </summary>
public sealed partial class MangopayApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Client id, API key and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public MangopayApiClient(MangopayApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.ApiKey))
			throw new ArgumentException("ClientId and ApiKey are required.", nameof(settings));

		var address = settings.Environment == MangopayEnvironment.Production ? "https://api.mangopay.com" : "https://api.sandbox.mangopay.com";
		HttpMessageHandler transportHandler = new MangopayAuthHandler(settings, new Uri(address), innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Mangopay", typeof(MangopayApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new MangopayTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client. The sandbox is the default; pass <see cref="MangopayEnvironment.Production"/> to move real money.</summary>
	/// <param name="clientId">The client id of the platform.</param>
	/// <param name="apiKey">The API key of the platform.</param>
	/// <param name="environment">The environment to use.</param>
	public static MangopayApiClient Create(string clientId, string apiKey, MangopayEnvironment environment = MangopayEnvironment.Sandbox) =>
		new(new MangopayApiSettings { ClientId = clientId, ApiKey = apiKey, Environment = environment });
}
