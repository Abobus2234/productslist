class Core
{
    private Storage _storage;

    public Core(Storage storage)
    {
        _storage = storage;
    }

    public List<Product> GetProducts(ProductType type, SortDirection sortDirection)
    {
        List<Product> products = _storage.GetProducts();

        if (type != ProductType.All)
        {
            products = products.Where(x => x.Type == type).ToList();
        }

        if (sortDirection != SortDirection.None)
        {
            if (sortDirection == SortDirection.Ascending)
            {
                products = products.OrderBy(x => x.Date).ToList();
            }
            else
            {
                products = products.OrderByDescending(x => x.Date).ToList();
            }
        }

        return products;
    }

    public void ToggleLikeProduct(int id)
    {
        Product product = _storage.GetProduct(id);
        _storage.UpdateProduct(id, !product.IsLiked);
    }
}
