using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DaemonJournal;

internal static class MarketData
{
	private static readonly HttpClient Client = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(6.0)
	};

	private static readonly ConcurrentDictionary<string, MarketQuote> Cache = new ConcurrentDictionary<string, MarketQuote>(StringComparer.OrdinalIgnoreCase);

	public static MarketQuote? Get(string symbol)
	{
		if (!Cache.TryGetValue(symbol, out MarketQuote value))
		{
			return null;
		}
		return value;
	}

	public static async Task<List<EconomicRelease>> UpcomingEvents(CancellationToken token = default(CancellationToken))
	{
		_ = 1;
		try
		{
			using HttpResponseMessage response = await Client.GetAsync("https://biquote.io/api/calendar/upcoming?limit=100&countries=US,EU,GB,JP", token);
			if (!response.IsSuccessStatusCode)
			{
				return new List<EconomicRelease>();
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
			List<EconomicRelease> list = new List<EconomicRelease>();
			foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
			{
				if (DateTimeOffset.TryParse(item.GetProperty("time").GetString(), out var result))
				{
					JsonElement value;
					string currency = (item.TryGetProperty("currency", out value) ? (value.GetString() ?? "") : string.Empty);
					JsonElement value2;
					string impact = (item.TryGetProperty("importance", out value2) ? (value2.GetString() ?? "low") : "low");
					JsonElement value3;
					string name = (item.TryGetProperty("name", out value3) ? (value3.GetString() ?? "Event") : "Event");
					list.Add(new EconomicRelease(result, currency, impact, name));
				}
			}
			return list;
		}
		catch
		{
			return new List<EconomicRelease>();
		}
	}

	public static async Task<IReadOnlyDictionary<string, MarketQuote>> RefreshMany(IEnumerable<string> symbols, CancellationToken token = default(CancellationToken))
	{
		List<string> list = symbols.Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
		if (list.Count == 0)
		{
			return new Dictionary<string, MarketQuote>();
		}
		try
		{
			string requestUri = "https://biquote.io/api/latest?" + string.Join("&", list.Select((string n) => "symbols=" + Uri.EscapeDataString(n)));
			using HttpResponseMessage response = await Client.GetAsync(requestUri, token);
			if (!response.IsSuccessStatusCode)
			{
				return new Dictionary<string, MarketQuote>();
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
			Dictionary<string, MarketQuote> dictionary = new Dictionary<string, MarketQuote>(StringComparer.OrdinalIgnoreCase);
			foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
			{
				JsonElement value = item.Value;
				JsonElement value2;
				string text = (value.TryGetProperty("symbol", out value2) ? (value2.GetString() ?? item.Name) : item.Name);
				JsonElement value4;
				JsonElement value5;
				DateTimeOffset result;
				JsonElement value6;
				JsonElement value7;
				JsonElement value8;
				MarketQuote value3 = new MarketQuote(text, value.GetProperty("mid").GetDouble(), value.TryGetProperty("dayDiffPercent", out value4) ? value4.GetDouble() : 0.0, (value.TryGetProperty("timestamp", out value5) && DateTimeOffset.TryParse(value5.GetString(), out result)) ? result : DateTimeOffset.UtcNow, value.TryGetProperty("stale", out value6) && value6.GetBoolean(), value.TryGetProperty("marketState", out value7) ? (value7.GetString() ?? "unknown") : "unknown", value.TryGetProperty("source", out value8) ? (value8.GetString() ?? "Market feed") : "Market feed");
				Cache[text] = value3;
				dictionary[text] = value3;
			}
			return dictionary;
		}
		catch
		{
			return new Dictionary<string, MarketQuote>();
		}
	}
}
