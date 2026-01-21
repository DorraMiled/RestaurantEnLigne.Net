using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Tp4Auth.Models
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Name { get; set; }
        public int? calories { get; set; }

        [ValidateNever]
        public ICollection<ProductIngredient> ProductIngredients { get; set; }
    }
}
