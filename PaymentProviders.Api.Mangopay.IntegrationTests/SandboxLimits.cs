namespace PaymentProviders.Api.Mangopay.IntegrationTests;

/// <summary>
/// Endpoints no test calls successfully on the sandbox as the platform is set up, each with the reason. An entry is
/// matched by the whole endpoint, such as <c>GET /v2.01/payins/{payInId}</c>, or by a path prefix such as
/// <c>/v2.01/disputes</c> (the endpoints below it).
/// </summary>
public static class SandboxLimits
{
	private static readonly Dictionary<string, string> Features = new()
	{
		["/v2.01/sca"] = "Strong customer authentication needs the user to confirm on a device.",
		["/v2.01/disputes"] = "Disputes are raised by a cardholder's bank.",
		["/v2.01/repudiations"] = "Repudiations come from disputes raised by a cardholder's bank.",
		["/v2.01/settlements"] = "Settlements need a settlement file for a dispute.",
		["/v2.01/mandates"] = "Mandates need a payer who signs on a Mangopay page.",
		["/v2.01/preauthorizations"] = "Preauthorizations need a registered card.",
		["/v2.01/extended-preauthorizations"] = "Preauthorizations need a registered card.",
		["/v2.01/payins"] = "Pay-ins need a card or a payment the payer completes on a payment page.",
		["/v3.0/payins"] = "Pay-ins need a card or a payment the payer completes on a payment page.",
		["/v2.01/payouts"] = "Payouts need a wallet funded by a pay-in.",
		["/v2.01/transfers"] = "Transfers need a wallet funded by a pay-in.",
		["/v2.01/refunds"] = "Refunds need a pay-in, transfer or payout.",
		["/v2.01/cards"] = "Cards are registered by the payer's browser on a tokenization page.",
		["/v2.01/cardregistrations"] = "Cards are registered by the payer's browser on a tokenization page.",
		["/v2.01/conversions"] = "Conversions need a funded wallet.",
		["/v2.01/identity-verifications"] = "Identity verification needs the real documents of a person.",
		["/v2.01/idvsessions"] = "Identity verification needs the real documents of a person.",
	};

	public static IReadOnlyDictionary<string, string> Reasons { get; } = EndpointReport.AllEndpoints()
		.Select(endpoint => (Endpoint: endpoint, Path: endpoint.Split(' ')[1]))
		.Select(entry => (entry.Endpoint, Reason: Features.TryGetValue(entry.Endpoint, out var exact)
			? exact
			: Features.FirstOrDefault(feature => !feature.Key.Contains(' ') && (entry.Path == feature.Key || entry.Path.StartsWith(feature.Key + "/", StringComparison.Ordinal))).Value))
		.Where(entry => entry.Reason != null)
		.ToDictionary(entry => entry.Endpoint, entry => entry.Reason);
}
