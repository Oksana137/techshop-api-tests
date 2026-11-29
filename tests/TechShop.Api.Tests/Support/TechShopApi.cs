using System.Net.Http.Headers;

namespace TechShop.Api.Tests.Support;

public sealed class TechShopApi : IDisposable
{
    private readonly HttpClient client;

    public TechShopApi()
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
