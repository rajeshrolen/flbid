using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Bigbot.Infrastructure.HttpClients
{
    public class OpenAiClient
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public OpenAiClient(HttpClient http, IConfiguration cfg)
        {
            _http = http;
            _apiKey = cfg["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:ApiKey missing");
        }

        public async Task<string> CreateResponseAsync(object payload, CancellationToken ct)
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "responses");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            Console.WriteLine(new Uri(_http.BaseAddress!, req.RequestUri!));

            using var res = await _http.SendAsync(req, ct);
            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);

            // Prefer output_text if present, otherwise fallback to full response string
            if (doc.RootElement.TryGetProperty("output_text", out var ot) && ot.ValueKind == JsonValueKind.String)
                return ot.GetString() ?? "";

            return json;
        }
    }

}

