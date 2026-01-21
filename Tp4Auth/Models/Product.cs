using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Tp4Auth.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int? Stock { get; set; }
        public int TotCalories => ProductIngredients?.Sum(pi => pi.Ingredient.calories ?? 0) ?? 0;
        public int CategoryId { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public string ImageUrl { get; set; } = "https://via.placeholder.com/150";

        [ValidateNever]
        public Category? Category { get; set; } // pour un produit qui appartient a une categorie 
        [ValidateNever]
        public ICollection<OrderItem> OrderItems { get; set; } // un produit peut etre dans plusiers orderitems 
        [ValidateNever]
        public ICollection<ProductIngredient> ProductIngredients { get; set; } //un produits peut avoir plusiers ingredients 





    }
}
