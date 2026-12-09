var repo = new ProductRepository(
    @"Server=(localdb)\MSSQLLocalDB;Database=Week4Db;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=5");

void Show(string title)
{
    Console.WriteLine($"--- {title}");
    var r = repo.GetAll(out var products);
    if (!r.Ok) { Console.WriteLine(r.Message); return; }
    foreach (var p in products) Console.WriteLine($"[{p.Id}] {p}");
}

Show("Start");

Console.WriteLine(repo.Add("O'Brien Cable", 99.50m, 5).Message);   // apostrophe test
Show("After add");

repo.GetAll(out var list);
int newId = list[^1].Id;                                            // the product we just added

Console.WriteLine(repo.Update(newId, "O'Brien Cable", 120m, 8).Message);
Show("After update");

Console.WriteLine(repo.Update(9999, "Ghost", 1m, 1).Message);      // ID that does not exist

Console.WriteLine(repo.Delete(newId).Message);
Console.WriteLine(repo.Delete(newId).Message);                      // already deleted
Show("End");