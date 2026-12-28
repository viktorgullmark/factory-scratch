using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MuseumEntry.Tests;

public sealed class PriceApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client = factory.CreateClient();

    private sealed record Quote(decimal Price, string Currency);

    [Fact]
    public async Task Health_returns_ok()
    {
        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(0, 80)]
    [InlineData(7, 80)]
    [InlineData(17, 80)]
    [InlineData(18, 150)]
    [InlineData(40, 150)]
    [InlineData(64, 150)]
    [InlineData(70, 100)]
    [InlineData(92, 100)]
    [InlineData(120, 100)]
    public async Task Price_depends_on_the_visitors_age(int age, int expected)
    {
        var response = await client.GetAsync($"/price?age={age}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var quote = await response.Content.ReadFromJsonAsync<Quote>(TestContext.Current.CancellationToken);
        Assert.Equal(expected, quote!.Price);
        Assert.Equal("SEK", quote.Currency);
    }

    [Theory]
    [InlineData("/price")]
    [InlineData("/price?age=")]
    [InlineData("/price?age=old")]
    [InlineData("/price?age=12.5")]
    [InlineData("/price?age=-1")]
    [InlineData("/price?age=121")]
    public async Task Bad_input_returns_400(string path)
    {
        var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
