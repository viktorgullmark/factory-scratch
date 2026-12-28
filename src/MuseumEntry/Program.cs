using MuseumEntry;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// The age is read as text, so that a missing or malformed age is a plain 400.
app.MapGet("/price", (string? age) =>
    int.TryParse(age, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var years)
    && PriceList.TryGetPrice(years, out var price)
        ? Results.Ok(new PriceResponse(price, PriceList.Currency))
        : Results.BadRequest());

app.Run();

public partial class Program;
