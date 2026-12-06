using System.Net;
using System.Text;

namespace PaymentProviders.Api.Mangopay.UnitTests;

/// <summary>Records the requests and answers them.</summary>
public class StubHandler : HttpMessageHandler
{
	private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

	public StubHandler(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) =>
		_respond = respond ?? (_ => Json(HttpStatusCode.OK, "{}"));

	public List<HttpRequestMessage> Requests { get; } = new();

	public List<string> Bodies { get; } = new();

	public List<string?> ContentTypes { get; } = new();

	/// <summary>The requests for an access token, which are answered without being counted in <see cref="Requests"/>.</summary>
	public List<HttpRequestMessage> TokenRequests { get; } = new();

	public List<string> TokenBodies { get; } = new();

	public string AccessToken { get; set; } = "token-1";

	public static HttpResponseMessage Json(HttpStatusCode status, string json) =>
		new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.RequestUri!.AbsolutePath == "/v2.01/oauth/token")
		{
			TokenRequests.Add(request);
			TokenBodies.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
			var token = Json(HttpStatusCode.OK, "{\"access_token\":\"" + AccessToken + "\",\"token_type\":\"bearer\",\"expires_in\":1199}");
			token.RequestMessage = request;
			return token;
		}

		Requests.Add(request);
		Bodies.Add(request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
		ContentTypes.Add(request.Content?.Headers.ContentType?.ToString());

		var response = _respond(request);
		response.RequestMessage ??= request;
		return response;
	}
}
