using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Mangopay.Transport;

internal sealed partial class MangopayTransport
{
	public IDictionary<string, string> Headers(MangopayRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(requestOptions?.IdempotencyKey))
			headers["Idempotency-Key"] = requestOptions!.IdempotencyKey!;
		return headers;
	}

	static partial void Annotate(MangopayResponse response, HttpResponseHeaders headers)
	{
		response.NumberOfPages = Number(headers, "x-number-of-pages");
		response.NumberOfItems = Number(headers, "x-number-of-items");
		response.RateLimit = Text(headers, "x-ratelimit");
		response.RateLimitRemaining = Text(headers, "x-ratelimit-remaining");
		response.RateLimitReset = Text(headers, "x-ratelimit-reset");
	}

	private static string? Text(HttpResponseHeaders headers, string name) =>
		headers.TryGetValues(name, out var values) ? string.Join(", ", values) : null;

	private static int? Number(HttpResponseHeaders headers, string name) =>
		headers.TryGetValues(name, out var values) && int.TryParse(values.FirstOrDefault(), out var number) ? number : null;

	// { Message, Type, Id, Date, errors }; the token endpoint answers { error, error_description }.
	private static MangopayError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			var error = new MangopayError
			{
				Message = Value(json, "Message") ?? Value(json, "error_description"),
				Type = Value(json, "Type") ?? Value(json, "error"),
				Id = Value(json, "Id")
			};
			if (json["Date"] is { Type: JTokenType.Integer or JTokenType.Float } date)
				error.Date = (double)date;
			if (json["errors"] is JObject fields)
				error.Errors = fields.Properties().ToDictionary(field => field.Name, field => field.Value.Type == JTokenType.String ? field.Value.ToString() : field.Value.ToString(Newtonsoft.Json.Formatting.None));

			if (error.Message != null || error.Type != null || error.Errors != null)
				return error;
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Value(JObject json, string name) =>
		json[name] is { Type: JTokenType.String } token ? token.ToString() : null;

	private static MangopayError Unreadable(string message) => new() { Message = message };
}
