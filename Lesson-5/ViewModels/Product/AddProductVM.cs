using System.ComponentModel.DataAnnotations;
using Lesson_5.DataAnnotations.Validations;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_5.ViewModels.Product;

[ModelMetadataType(typeof(ProductValidetion))]
public class AddProductVM
{

    public string Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public int? ProductCatagoriId { get; set; }

}
