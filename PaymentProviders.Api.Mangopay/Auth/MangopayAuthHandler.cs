using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Mangopay.Auth;

/// <summary>
/// Adds the access token of the platform to every request, fetching and renewing it as needed, and puts the client id
/// into the path after the version segment. A request that already carries an <c>Authorization</c> header is sent as it is.
/// </summary>
internal sealed class MangopayAuthHandler : DelegatingHandler
{
	private static readonly TimeSpan Margin = TimeSpan.FromSeconds(30);

	// The first path segment that is not followed by the client id.
	private static readonly string[] WithoutClientId = { "oauth", "countries" };

	private readonly MangopayApiSettings _settings;
	private readonly Uri _tokenAddress;
	private readonly SemaphoreSlim _lock = new(1, 1);
	private string? _token;
	private DateTimeOffset _expires;

	public MangopayAuthHandler(MangopayApiSettings settings, Uri address, HttpMessageHandler inner) : base(inner)
	{
		_settings = settings;
		_tokenAddress = new Uri(address.AbsoluteUri.TrimEnd('/') + "/v2.01/oauth/token");
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.RequestUri = WithClientId(request.RequestUri!);
		if (request.Headers.Authorization != null)
			return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

		var token = await TokenAsync(cancellationToken).ConfigureAwait(false);
		if (token.Failure != null)
		{
			token.Failure.RequestMessage = request;
			return token.Failure;
		}

		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
		var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
		if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
			Forget(token.Value!);
		return response;
	}

	private Uri WithClientId(Uri uri)
	{
		var path = uri.AbsolutePath;
		var parts = path.Split(new[] { '/' }, 4);
		// parts: "", version, first segment, rest
		if (parts.Length < 3 || parts[1].Length == 0 || (parts[1][0] != 'v') || Array.IndexOf(WithoutClientId, parts[2]) >= 0)
			return uri;

		var builder = new UriBuilder(uri) { Path = "/" + parts[1] + "/" + Uri.EscapeDataString(_settings.ClientId) + "/" + string.Join("/", parts.Skip(2)) };
		return builder.Uri;
	}

	private async Task<(string? Value, HttpResponseMessage? Failure)> TokenAsync(CancellationToken cancellationToken)
	{
		await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (_token != null && DateTimeOffset.UtcNow < _expires)
				return (_token, null);

			using var request = new HttpRequestMessage(HttpMethod.Post, _tokenAddress)
			{
				Content = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("grant_type", "client_credentials") })
			};
			request.Headers.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Mangopay", typeof(MangopayAuthHandler).Assembly.GetName().Version?.ToString(3)));
			var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(_settings.ClientId + ":" + _settings.ApiKey));
			request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
			var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
			var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
			JObject? json = null;
			if (response.IsSuccessStatusCode)
			{
				try
				{
					json = JObject.Parse(text);
				}
				catch (Newtonsoft.Json.JsonException)
				{
					// handled below
				}
			}

			var token = json?.Value<string>("access_token");
			if (token == null)
			{
				// the answer of the token endpoint becomes the answer of the call
				response.Content = new StringContent(text, Encoding.UTF8, "application/json");
				return (null, response);
			}

			response.Dispose();
			_token = token;
			_expires = DateTimeOffset.UtcNow.AddSeconds(json!.Value<int?>("expires_in") ?? 1200) - Margin;
			return (_token, null);
		}
		finally
		{
			_lock.Release();
		}
	}

	private void Forget(string token)
	{
		_lock.Wait();
		try
		{
			if (_token == token)
				_token = null;
		}
		finally
		{
			_lock.Release();
		}
	}
}
