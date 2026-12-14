using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype;

// All SQL for the Users table. Every value goes in as a parameter.
class UserRepository
{
    private const string FriendlyError =
        "Cannot read the user list. Check that the database is set up, then try again.";

    private static void LogError(SqlException ex, [CallerMemberName] string operation = "") =>
        AppLog.Write("ERROR", $"User {operation} failed: database error {ex.Number}: {ex.Message}");

    public Result HasUsers(out bool any)
    {
        any = false;
        try
        {
            using var conn = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
            conn.Open();
            any = (int)cmd.ExecuteScalar() > 0;
            return Result.Success("");
        }
        catch (SqlException ex)
        {
            LogError(ex);
            return Result.Fail(FriendlyError);
        }
    }

    public Result Add(string username, byte[] salt, byte[] hash)
    {
        const string sql = "INSERT INTO Users (Username, Salt, Hash) VALUES (@username, @salt, @hash)";
        try
        {
            using var conn = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
            cmd.Parameters.Add("@salt", SqlDbType.VarBinary, 16).Value = salt;
            cmd.Parameters.Add("@hash", SqlDbType.VarBinary, 32).Value = hash;
            conn.Open();
            cmd.ExecuteNonQuery();
            return Result.Success("Account created.");
        }
        catch (SqlException ex)
        {
            LogError(ex);
            return Result.Fail("The account could not be saved. Please try again.");
        }
    }

    // salt and hash stay null when there is no such user
    public Result Find(string username, out byte[]? salt, out byte[]? hash)
    {
        salt = null;
        hash = null;
        try
        {
            using var conn = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand("SELECT Salt, Hash FROM Users WHERE Username = @username", conn);
            cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                salt = (byte[])reader["Salt"];
                hash = (byte[])reader["Hash"];
            }
            return Result.Success("");
        }
        catch (SqlException ex)
        {
            LogError(ex);
            return Result.Fail(FriendlyError);
        }
    }
}
