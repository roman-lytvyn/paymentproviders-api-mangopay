using System.Text.Json;

namespace PaymentProviders.Api.Mangopay.IntegrationTests;

/// <summary>
/// The Mangopay sandbox the integration tests run against, from the environment variables <c>MANGOPAY_CLIENT_ID</c>
/// and <c>MANGOPAY_API_KEY</c>, or from a JSON file named by <c>MANGOPAY_KEY_FILE</c> with the members
/// <c>clientId</c> and <c>apiKey</c>. The tests always use the sandbox environment, so no real money moves.
/// </summary>
public static class SandboxConfig
{
	public static string? ClientId => Read("MANGOPAY_CLIENT_ID") ?? FromFile("clientId");

	public static string? ApiKey => Read("MANGOPAY_API_KEY") ?? FromFile("apiKey");

	public static bool IsConfigured => ClientId != null && ApiKey != null;

	private static string? Read(string name)
	{
		var value = Environment.GetEnvironmentVariable(name);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Read("MANGOPAY_KEY_FILE");
		if (path == null || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;

		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return string.IsNullOrWhiteSpace(property.Value.GetString()) ? null : property.Value.GetString()!.Trim();
		return null;
	}
}
