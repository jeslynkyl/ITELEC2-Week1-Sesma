var laptop = new Product("Laptop", 35000m, 5);
var mouse = new Product("Mouse", 500m, 10);

Console.WriteLine($"Laptop sell 2: {laptop.Sell(2)}");
Console.WriteLine($"Laptop stock: {laptop.Stock}");
Console.WriteLine($"Laptop sell 5 (only 3 left): {laptop.Sell(5)}");
Console.WriteLine($"Laptop stock after rejected sale: {laptop.Stock}");

Console.WriteLine($"Mouse sell 10: {mouse.Sell(10)}");
Console.WriteLine($"Mouse stock: {mouse.Stock}");
Console.WriteLine($"Mouse restock 5: {mouse.Restock(5)}");
Console.WriteLine($"Mouse stock after restock: {mouse.Stock}");