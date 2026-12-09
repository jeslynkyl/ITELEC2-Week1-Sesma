static class ProductValidator
{
    // Business limits (chosen by me; the database only requires Price >= 0 and Stock >= 0)
    public const int MaxNameLength = 100;
    public const decimal MaxPrice = 1_000_000m;
    public const int MaxStock = 100_000;

    public static bool TryValidate(string? nameText, string? priceText, string? stockText,
        out string name, out decimal price, out int stock, out string error)
    {
        name = (nameText ?? "").Trim();
        price = 0;
        stock = 0;
        error = "";

        if (name.Length == 0)
        {
            error = "Name is required.";
            return false;
        }
        if (name.Length > MaxNameLength)
        {
            error = $"Name must be {MaxNameLength} characters or fewer.";
            return false;
        }

        if (!decimal.TryParse(priceText, out price))
        {
            error = "Price must be a number.";
            return false;
        }
        if (price < 0 || price > MaxPrice)
        {
            error = $"Price must be between 0 and {MaxPrice:N0}.";
            return false;
        }
        if (decimal.Round(price, 2) != price)
        {
            error = "Price can have at most 2 decimal places.";
            return false;
        }

        if (!int.TryParse(stockText, out stock))
        {
            error = "Stock must be a whole number.";
            return false;
        }
        if (stock < 0 || stock > MaxStock)
        {
            error = $"Stock must be between 0 and {MaxStock:N0}.";
            return false;
        }

        return true;
    }

    public static bool TryParseId(string? idText, out int id, out string error)
    {
        error = "";
        if (!int.TryParse(idText, out id) || id <= 0)
        {
            error = "ID must be a whole number greater than 0.";
            return false;
        }
        return true;
    }
}