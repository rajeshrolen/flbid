using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Bigbot.Infrastructure.HttpClients
{
    public class GeminiClient
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _cfg;

        public GeminiClient(HttpClient http, IConfiguration cfg)
        {
            _http = http;
            _cfg = cfg;
        }

        public async Task<string> GenerateBidJsonAsync(string prompt, CancellationToken ct)
        {
            var apiKey = _cfg["Gemini:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_GEMINI_API_KEY")
                throw new InvalidOperationException("Gemini:ApiKey is missing.");

            var model = _cfg["Gemini:Model"] ?? "gemini-2.5-flash";

            // Endpoint: POST /v1beta/models/{model}:generateContent  (relative to https://generativelanguage.googleapis.com)
            // See service endpoint + method list in Google AI docs.
            var url = $"v1beta/models/{model}:generateContent?key={apiKey}";

            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Ask for JSON only (we still validate/parse defensively)
            var body = new
            {
                contents = new object[]
                {
                new {
                    role = "user",
                    parts = new object[]
                    {
                        new { text = prompt }
                    }
                }
                }
            };

            req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using var res = await _http.SendAsync(req, ct);
            var resText = await res.Content.ReadAsStringAsync(ct);

            if (!res.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini failed: {(int)res.StatusCode} {res.ReasonPhrase}\n{resText}");

            using var doc = JsonDocument.Parse(resText);

            // Typical shape: candidates[0].content.parts[0].text
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? throw new InvalidOperationException("Gemini returned empty text.");
        }

    }
}
