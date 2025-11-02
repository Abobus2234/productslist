class Storage
{
    private List<Product> _products = new List<Product>()
    {
        new Product() { Id = 0, Name = "Acer Nitro 5", Type = ProductType.Laptop, Date = new DateTime(2025, 10, 1) },
        new Product() { Id = 1, Name = "Lenovo Legion", Type = ProductType.Laptop, Date = new DateTime(2024, 5, 25) },
        new Product() { Id = 2, Name = "Asus Tuf Gaming", Type = ProductType.Laptop, Date = new DateTime(2023, 6, 8) },
        new Product() { Id = 3, Name = "Samsung galaxy note 5", Type = ProductType.Phone, Date = new DateTime(2012, 1, 13) },
        new Product() { Id = 4, Name = "Iphone 4", Type = ProductType.Phone, Date = new DateTime(2010, 8, 17) },
        new Product() { Id = 5, Name = "Hyperx wireless Headphones", Type = ProductType.Audio, Date = new DateTime(2024, 3, 22) },
    };

    public List<Product> GetProducts()
    {
        return _products;
    }

    public Product GetProduct(int id)
    {
        return _products.First(x => x.Id == id);
    }

    public void UpdateProduct(int id, bool isLiked)
    {
        Product? product = _products.First(x => x.Id == id);
        product.IsLiked = isLiked;
    }
}
