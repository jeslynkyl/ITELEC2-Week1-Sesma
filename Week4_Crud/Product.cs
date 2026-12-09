class Product
{
    public int Id { get; set; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(string name, decimal price, int stock)
    {
        if (stock < 0) throw new ArgumentException("Starting stock cannot be negative.");
        Name = name;
        Price = price;
        Stock = stock;
    }

    public bool Sell(int quantity)
    {
        if (quantity <= 0 || quantity > Stock) return false;
        Stock -= quantity;
        return true;
    }

    public bool Restock(int quantity)
    {
        if (quantity <= 0) return false;
        Stock += quantity;
        return true;
    }

    public override string ToString() => $"{Name} - PHP {Price:N2} - Stock: {Stock}";
}