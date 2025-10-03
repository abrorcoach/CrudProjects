namespace CqrsProduct.Application.Dtos;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public string SKU { get; set; }
    public string Category { get; set; }
    public int StockQuantity { get; set; }
    public string Manufacturer { get; set; }
    public double Weight { get; set; }
    public string Dimensions { get; set; }
    public DateTime ReleaseDate { get; set; }
}