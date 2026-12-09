using Microsoft.Data.SqlClient;

class Program
{
    static string cs = @"Server=(localdb)\MSSQLLocalDB;Database=Week4AuditDb;Integrated Security=true;TrustServerCertificate=true";

    static void Main()
    {
        AddStudent("O'Brien", "BSIT", "2");
        // AddStudent("Ana Reyes", "BSIT", "abc");
        // AddStudent("Ana Reyes", "BSIT", "9");
        // UpdateCourse(1, "BSCS");
        Console.WriteLine("Done.");
    }

    // ---- BROKEN CODE FROM THE SLIDES (do not fix yet) ----
    public static void AddStudent(string name, string course, string year)
    {
        var conn = new SqlConnection(cs);
        conn.Open();
        int y = int.Parse(year);
        string sql = "INSERT INTO Students (FullName, Course, YearLevel) VALUES ('"
                   + name + "', '" + course + "', " + y + ")";
        try { new SqlCommand(sql, conn).ExecuteNonQuery(); }
        catch (Exception) { }
    }

    public static void UpdateCourse(int id, string course)
    {
        using var conn = new SqlConnection(cs);
        conn.Open();
        var sql = "UPDATE Students SET Course = '" + course + "'";
        new SqlCommand(sql, conn).ExecuteNonQuery();
    }
}