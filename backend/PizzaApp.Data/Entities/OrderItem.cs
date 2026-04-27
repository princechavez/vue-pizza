namespace PizzaApp.Data.Entities;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    
    public Guid PizzaId { get; set; }
    public Pizza Pizza { get; set; } = null!;
    
    public int Quantity { get; set; }
    public decimal PriceAtOrder { get; set; }
}
