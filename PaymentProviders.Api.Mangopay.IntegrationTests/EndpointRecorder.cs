using System.Collections.Concurrent;

namespace PaymentProviders.Api.Mangopay.IntegrationTests;

/// <summary>Remembers every request the tests send and the status Mangopay answered with.</summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendAsync(request, cancellationToken);
		Calls.Enqueue((request.Method.Method, WithoutClientId(request.RequestUri!.AbsolutePath), (int)response.StatusCode));
		return response;
	}

	/// <summary>The endpoint list leaves the client id out, which the client puts after the version segment.</summary>
	private static string WithoutClientId(string path)
	{
		var parts = path.Split('/');
		return parts.Length > 2 && parts[2] == Uri.EscapeDataString(SandboxConfig.ClientId ?? "") ? string.Join("/", parts.Take(2).Concat(parts.Skip(3))) : path;
	}
}
