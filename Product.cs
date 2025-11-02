class Product
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required ProductType Type { get; init; }
    public required DateTime Date { get; init; }
    public bool IsLiked { get; set; } = false;
}