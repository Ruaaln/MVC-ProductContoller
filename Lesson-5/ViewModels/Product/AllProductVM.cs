using Lesson_5.Models;

namespace Lesson_5.ViewModels.Product;

public class AllProductVM
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public ProductCatagori ProductCatagori { get; set; }

}
