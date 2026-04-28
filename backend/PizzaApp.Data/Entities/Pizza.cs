using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaApp.Data.Entities;

public class Pizza : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    
    // Navigation properties
    public ICollection<PizzaTopping> PizzaToppings { get; set; } = new List<PizzaTopping>();
    
    // Computed property (not mapped to DB)
    [NotMapped]
    public decimal ComputedPrice => BasePrice + (PizzaToppings?.Sum(pt => pt.Topping?.Price ?? 0) ?? 0);
}
