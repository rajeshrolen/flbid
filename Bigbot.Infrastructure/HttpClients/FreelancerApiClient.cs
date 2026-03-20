using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bigbot.Infrastructure.HttpClients
{
    public class FreelancerApiClient
    {

        private readonly HttpClient _http;
        public FreelancerApiClient(HttpClient http) => _http = http;

        public async Task<JsonDocument> GetAsync(string path, string accessToken, CancellationToken ct)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, path);
            req.Headers.Add("freelancer-oauth-v1", accessToken);

            Console.WriteLine("BaseAddress = " + _http.BaseAddress);
            var finalUri = new Uri(_http.BaseAddress!, path);
            Console.WriteLine(finalUri);
            using var res = await _http.SendAsync(req, ct);

            res.EnsureSuccessStatusCode();

            var stream = await res.Content.ReadAsStreamAsync(ct);
            return await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        }

        public async Task<JsonDocument> PostJsonAsync(string path, string accessToken, object body, CancellationToken ct)
        {
            Uri uri;
            if (Uri.TryCreate(path, UriKind.Absolute, out var abs))
                uri = abs;
            else if (_http.BaseAddress != null)
                uri = new Uri(_http.BaseAddress, path);
            else
                throw new InvalidOperationException("HttpClient BaseAddress is not set.");

            using var req = new HttpRequestMessage(HttpMethod.Post, uri);
            req.Headers.Add("freelancer-oauth-v1", accessToken);
            req.Headers.Accept.ParseAdd("application/json");
            req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using var res = await _http.SendAsync(req, ct);


            // IMPORTANT: read response body even on errors
            var raw = await res.Content.ReadAsStringAsync(ct);

            if (!res.IsSuccessStatusCode)
            {
                // Now you'll see the real Freelancer error response JSON/text
                throw new HttpRequestException(
                    $"Freelancer POST failed: {(int)res.StatusCode} {res.ReasonPhrase}\n" +
                    $"URL: {uri}\n" +
                    $"REQUEST BODY: {JsonSerializer.Serialize(body)}\n" +
                    $"RESPONSE: {raw}"
                );
            }

            return JsonDocument.Parse(raw);

            //using var req = new HttpRequestMessage(HttpMethod.Post, path);
            //req.Headers.Add("freelancer-oauth-v1", accessToken);
            //req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            //using var res = await _http.SendAsync(req, ct);
            //res.EnsureSuccessStatusCode();

            //var stream = await res.Content.ReadAsStreamAsync(ct);
            //return await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        }

        public async Task<long> GetMyUserIdAsync(string accessToken, CancellationToken ct)
        {
            using var doc = await GetAsync("users/0.1/self/", accessToken, ct);

            // Most common shape:
            // { "result": { "id": 123456 } }
            return doc.RootElement.GetProperty("result").GetProperty("id").GetInt64();
        }

    }

}

