using SockSavvy.Models;

public class AddProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Sku { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public int StockQuantity { get; set; }
    public int Status { get; set; }
    public string Material { get; set; }
    public string Pattern { get; set; }
    public string Type { get; set; }
    public string Gender { get; set; }
    public string CareInstructions { get; set; }
    public decimal? Weight { get; set; }
    public bool IsFeatured { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public int? BrandId { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryText { get; set; }

}
