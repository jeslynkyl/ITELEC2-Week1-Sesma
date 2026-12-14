namespace Week3_Prototype;

static class Db
{
    // Windows sign-in (Integrated Security), so there is no password in the code
    public const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=Week4Db;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=5";
}
