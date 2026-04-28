namespace PizzaApp.DTO.Responses;

public class CartItemDto
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public PizzaDto Pizza { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}
