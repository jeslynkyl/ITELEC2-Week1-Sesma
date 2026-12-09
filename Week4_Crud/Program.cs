var repo = new ProductRepository(
    @"Server=(localdb)\MSSQLLocalDB;Database=Week4Db;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=5");

string Ask(string label)
{
    Console.Write(label);
    return Console.ReadLine() ?? "";
}

void ShowAll()
{
    var result = repo.GetAll(out var products);
    if (!result.Ok) { Console.WriteLine(result.Message); return; }
    if (products.Count == 0) { Console.WriteLine("No products yet."); return; }
    foreach (var p in products) Console.WriteLine($"[{p.Id}] {p}");
}

void AddProduct()
{
    string n = Ask("Name: ");
    string pr = Ask("Price: ");
    string st = Ask("Stock: ");
    if (!ProductValidator.TryValidate(n, pr, st, out var name, out var price, out var stock, out var error))
    {
        Console.WriteLine(error);
        return;
    }
    Console.WriteLine(repo.Add(name, price, stock).Message);
}

void UpdateProduct()
{
    ShowAll();
    if (!ProductValidator.TryParseId(Ask("ID to update: "), out var id, out var idError))
    {
        Console.WriteLine(idError);
        return;
    }
    string n = Ask("New name: ");
    string pr = Ask("New price: ");
    string st = Ask("New stock: ");
    if (!ProductValidator.TryValidate(n, pr, st, out var name, out var price, out var stock, out var error))
    {
        Console.WriteLine(error);
        return;
    }
    Console.WriteLine(repo.Update(id, name, price, stock).Message);
}

void DeleteProduct()
{
    ShowAll();
    if (!ProductValidator.TryParseId(Ask("ID to delete: "), out var id, out var idError))
    {
        Console.WriteLine(idError);
        return;
    }
    if (!Ask($"Delete product {id}? (Y/N): ").Trim().Equals("Y", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Delete canceled.");
        return;
    }
    Console.WriteLine(repo.Delete(id).Message);
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Product Inventory ===");
    Console.WriteLine("1 = List   2 = Add   3 = Update   4 = Delete   0 = Exit");
    switch (Ask("Choose: ").Trim())
    {
        case "1": ShowAll(); break;
        case "2": AddProduct(); break;
        case "3": UpdateProduct(); break;
        case "4": DeleteProduct(); break;
        case "0": return;
        default: Console.WriteLine("Please choose 0 to 4."); break;
    }
}