namespace PizzaApp.DTO.Responses;

public class OrderItemDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public PizzaDto Pizza { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal PriceAtOrder { get; set; }
    public decimal Subtotal { get; set; }
}
