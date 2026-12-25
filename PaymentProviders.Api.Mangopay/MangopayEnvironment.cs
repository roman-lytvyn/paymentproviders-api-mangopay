namespace PaymentProviders.Api.Mangopay;

/// <summary>The Mangopay environment a client talks to.</summary>
public enum MangopayEnvironment
{
	/// <summary>The sandbox: <c>api.sandbox.mangopay.com</c>.</summary>
	Sandbox,

	/// <summary>The production environment: <c>api.mangopay.com</c>.</summary>
	Production
}
