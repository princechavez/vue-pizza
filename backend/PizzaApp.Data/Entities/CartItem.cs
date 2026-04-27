namespace PizzaApp.Data.Entities;

public class CartItem
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    
    public Guid PizzaId { get; set; }
    public Pizza Pizza { get; set; } = null!;
    
    public int Quantity { get; set; }
}
