class UI
{
    Core _core;

    public UI(Core core)
    {
        _core = core;
    }

    SortDirection sortDirection = SortDirection.None;
    ProductType productType = ProductType.All;

    public void Start()
    {
        while (true)
        {
            Console.WriteLine("Select option:");
            Console.WriteLine($"1. Show products");
            Console.WriteLine($"2. Show Filtered products by type");
            Console.WriteLine($"3. Sort products by date");
            Console.WriteLine($"4. Like product");
            Console.WriteLine($"5. Exit");
            MenuOption selectedOption = (MenuOption)Convert.ToInt32(Console.ReadLine());

            switch (selectedOption)
            {
                case MenuOption.ShowProducts:
                    ShowProducts(productType, sortDirection);
                    break;
                case MenuOption.FilterProducts:
                    productType = GetEnteredType();
                    break;
                case MenuOption.SortProducts:
                    sortDirection = GetEnteredSortDirection();
                    break;
                case MenuOption.LikeProduct:
                    int id = GetEnteredId();
                    ToggleLikeProduct(id);
                    break;
                case MenuOption.Exit:
                    return;
            }
        }
    }

    private ProductType GetEnteredType()
    {
        string? selectedType = Console.ReadLine();
        if (selectedType == ProductType.Laptop.ToString())
        {
            return ProductType.Laptop;
        }
        if (selectedType == ProductType.Phone.ToString())
        {
            return ProductType.Phone;
        }

        return ProductType.All;
    }

    private SortDirection GetEnteredSortDirection()
    {
        string? selectedSortDirection = Console.ReadLine();
        if (selectedSortDirection == SortDirection.Ascending.ToString())
        {
            return SortDirection.Ascending;
        }
        if (selectedSortDirection == SortDirection.Descending.ToString())
        {
            return SortDirection.Descending;
        }

        return SortDirection.None;
    }

    private int GetEnteredId()
    {
        return Convert.ToInt32(Console.ReadLine());
    }

    private void ShowProducts(ProductType type, SortDirection sortDirection)
    {
        List<Product> products = _core.GetProducts(type, sortDirection);

        foreach (var product in products)
        {
            Console.Write(product.IsLiked ? "[+]" : "[ ]");
            Console.WriteLine($" Id - {product.Id}, Name = {product.Name}, Type = {product.Type}, Date - {product.Date:d}");
        }
    }

    private void ToggleLikeProduct(int id)
    {
        _core.ToggleLikeProduct(id);
    }
}