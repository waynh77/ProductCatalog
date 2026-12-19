namespace ProductCatalog.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    // Konstruktor kosong untuk kebutuhan EF Core
    private Product() { }

    // Factory method untuk menjaga aturan bisnis (invariants)
    public static Product Create(string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nama produk tidak boleh kosong.", nameof(name));

        if (price <= 0)
            throw new ArgumentException("Harga produk harus lebih besar dari nol.", nameof(price));

        if (stock < 0)
            throw new ArgumentException("Stok produk tidak boleh negatif.", nameof(stock));

        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description.Trim(),
            Price = price,
            Stock = stock,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nama produk tidak boleh kosong.", nameof(name));

        if (price <= 0)
            throw new ArgumentException("Harga produk harus lebih besar dari nol.", nameof(price));

        if (stock < 0)
            throw new ArgumentException("Stok produk tidak boleh negatif.", nameof(stock));

        Name = name.Trim();
        Description = description.Trim();
        Price = price;
        Stock = stock;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}