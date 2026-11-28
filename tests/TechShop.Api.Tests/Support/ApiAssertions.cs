using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace TechShop.Api.Tests.Support;

internal static class ApiAssertions
{
    internal static async Task<T> JsonAsync<T>(HttpResponseMessage response, HttpStatusCode expectedStatus)
        where T : class
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content.ReadFromJsonAsync<T>();
        Assert.NotNull(body);
        return body;
    }
}
