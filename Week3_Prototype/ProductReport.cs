using System.Globalization;
using System.Text;

namespace Week3_Prototype;

// Writes the product list to a CSV file that Excel can open
static class ProductReport
{
    public static Result Save(string path, List<Product> products)
    {
        try
        {
            // UTF-8 with a marker so Excel reads special characters correctly
            using var writer = new StreamWriter(path, false, new UTF8Encoding(true));

            writer.WriteLine(Quote("Product Inventory Report"));
            writer.WriteLine(Quote($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}"));
            writer.WriteLine(Quote($"Number of products: {products.Count}"));
            writer.WriteLine();
            writer.WriteLine("ProductId,Name,Price,Stock");

            foreach (var p in products)
            {
                string price = p.Price.ToString("0.00", CultureInfo.InvariantCulture);
                writer.WriteLine($"{p.Id},{Quote(p.Name)},{price},{p.Stock}");
            }

            return Result.Success($"Report saved: {Path.GetFileName(path)}");
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Fail("No permission to save there. Choose another folder.");
        }
        catch (IOException)
        {
            return Result.Fail("The report could not be saved. Close the file if it is open, then try again.");
        }
    }

    // Wraps text in quotes and doubles any quote marks inside it
    private static string Quote(string text) => "\"" + text.Replace("\"", "\"\"") + "\"";
}
