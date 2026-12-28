using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MuseumEntry.Tests;

public sealed class SeniorAgeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private sealed record Quote(decimal Price, string Currency);

    [Fact]
    public async Task A_visitor_aged_65_pays_the_senior_price()
    {
        var quote = await factory.CreateClient().GetFromJsonAsync<Quote>("/price?age=65", TestContext.Current.CancellationToken);

        Assert.Equal(100, quote!.Price);
    }
}
