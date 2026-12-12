using System.Net.Http.Headers;

namespace TechShop.Tests.Api.Support;

public sealed class TechShopHttpClient : IDisposable
{
    private readonly HttpClient client;

    public TechShopHttpClient()
    {
        client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = new Uri("https://final-project-1tn9.onrender.com/"),
            Timeout = TimeSpan.FromSeconds(60)
        };
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    internal Task<HttpResponseMessage> GetAsync(string route) => client.GetAsync(route);

    public void Dispose() => client.Dispose();
}
