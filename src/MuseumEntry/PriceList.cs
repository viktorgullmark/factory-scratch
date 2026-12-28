namespace MuseumEntry;

public sealed record PriceResponse(decimal Price, string Currency);

public static class PriceList
{
    public const string Currency = "SEK";

    public const int MaxAge = 120;

    private const decimal ChildPrice = 80m;

    private const decimal AdultPrice = 150m;

    private const decimal SeniorPrice = 100m;

    public static bool TryGetPrice(int age, out decimal price)
    {
        price = 0m;
        if (age < 0 || age > MaxAge)
        {
            return false;
        }

        if (age < 18)
        {
            price = ChildPrice;
        }
        else if (age >= 65)
        {
            price = SeniorPrice;
        }
        else
        {
            price = AdultPrice;
        }

        return true;
    }
}
