using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // CREATE
    public Result Add(string name, decimal price, int stock)
    {
        const string sql = "INSERT INTO Products (Name, Price, Stock) VALUES (@name, @price, @stock)";
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            AddProductParameters(cmd, name, price, stock);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            return rows == 1 ? Result.Success($"Added: {name}.") : Result.Fail("Nothing was added.");
        }
        catch (SqlException ex)
        {
            return Fail(ex);
        }
    }

    // READ
    public Result GetAll(out List<Product> products)
    {
        products = new List<Product>();
        const string sql = "SELECT ProductId, Name, Price, Stock FROM Products ORDER BY ProductId";
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product(reader.GetString(1), reader.GetDecimal(2), reader.GetInt32(3))
                {
                    Id = reader.GetInt32(0)
                });
            }
            return Result.Success($"{products.Count} product(s) loaded.");
        }
        catch (SqlException ex)
        {
            return Fail(ex);
        }
    }

    // SEARCH by part of a name. An empty term returns every product.
    public Result Search(string term, out List<Product> products)
    {
        products = new List<Product>();
        const string sql = "SELECT ProductId, Name, Price, Stock FROM Products " +
                           "WHERE Name LIKE @name ORDER BY ProductId";
        // Treat %, _ and [ as normal characters, not as LIKE wildcards
        string safe = term.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 302).Value = $"%{safe}%";
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product(reader.GetString(1), reader.GetDecimal(2), reader.GetInt32(3))
                {
                    Id = reader.GetInt32(0)
                });
            }
            return Result.Success($"{products.Count} product(s) found.");
        }
        catch (SqlException ex)
        {
            return Fail(ex);
        }
    }

    // UPDATE (one row only, chosen by primary key)
    public Result Update(int id, string name, decimal price, int stock)
    {
        const string sql = "UPDATE Products SET Name = @name, Price = @price, Stock = @stock WHERE ProductId = @id";
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            AddProductParameters(cmd, name, price, stock);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            return rows == 1 ? Result.Success($"Updated product {id}.") : Result.Fail($"No product with ID {id} was found.");
        }
        catch (SqlException ex)
        {
            return Fail(ex);
        }
    }

    // DELETE (one row only, chosen by primary key)
    public Result Delete(int id)
    {
        const string sql = "DELETE FROM Products WHERE ProductId = @id";
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            return rows == 1 ? Result.Success($"Deleted product {id}.") : Result.Fail($"No product with ID {id} was found.");
        }
        catch (SqlException ex)
        {
            return Fail(ex);
        }
    }

    // Typed parameters: the user's text can never become SQL code.
    private static void AddProductParameters(SqlCommand cmd, string name, decimal price, int stock)
    {
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
        var priceParam = cmd.Parameters.Add("@price", SqlDbType.Decimal);
        priceParam.Precision = 10;
        priceParam.Scale = 2;
        priceParam.Value = price;
        cmd.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
    }

    // Friendly message for the user, full details to a log file for the developer.
    private static Result Fail(SqlException ex, [CallerMemberName] string operation = "")
    {
        AppLog.Write("ERROR", $"Product {operation} failed: database error {ex.Number}: {ex.Message}");
        string message = ex.Number switch
        {
            547 => "That value is not allowed by the database rules (check price and stock).",
            4060 or 18456 or 53 or -1 or 2 or 26 or 40 or 10060 => "Cannot connect to the database. Please try again later.",
            _ => "A database error occurred. Please try again."
        };
        return Result.Fail(message);
    }
}