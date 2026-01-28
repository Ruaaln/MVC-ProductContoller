namespace Lesson_5.Models;

public class Product 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ProductCatagori ProductCatagori { get; set; } = null!;
}
