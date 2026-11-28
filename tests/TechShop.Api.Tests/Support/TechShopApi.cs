using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TechShop.Api.Tests.Support;

public sealed class TechShopApi : IDisposable
{
    private readonly HttpClient client;

    public TechShopApi()
    {
        var url = Environment.GetEnvironmentVariable("TECHSHOP_API_URL") ?? "http://localhost:3000";
        if (!Uri.TryCreate(url.TrimEnd('/') + "/", UriKind.Absolute, out var baseAddress)
            || baseAddress.Scheme is not ("http" or "https")
            || !string.IsNullOrEmpty(baseAddress.UserInfo)
            || !string.IsNullOrEmpty(baseAddress.Query)
            || !string.IsNullOrEmpty(baseAddress.Fragment))
        {
            throw new InvalidOperationException("TECHSHOP_API_URL must be an absolute HTTP(S) API base URL.");
        }

        client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = baseAddress,
            Timeout = TimeSpan.FromSeconds(60)
        };
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    internal Task<HttpResponseMessage> GetAsync(string route, string? token = null) =>
        SendAsync(HttpMethod.Get, route, token: token);

    internal Task<HttpResponseMessage> PostAsync(
        string route, object body, string? token = null, string? idempotencyKey = null) =>
        SendAsync(HttpMethod.Post, route, body, token, idempotencyKey);

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string route, object? body = null, string? token = null,
        string? idempotencyKey = null)
    {
        if (method == HttpMethod.Post && !client.BaseAddress!.IsLoopback)
        {
            throw new InvalidOperationException(
                "Run write scenarios against a local TechShop instance. Use --filter Mode=Smoke for a hosted API.");
        }

        using var request = new HttpRequestMessage(method, route);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (token is not null)
        {
            request.Headers.TryAddWithoutValidation("Authorization", token);
        }

        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        return await client.SendAsync(request);
    }

    public void Dispose() => client.Dispose();
}
