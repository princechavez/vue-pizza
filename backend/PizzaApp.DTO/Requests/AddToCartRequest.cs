namespace PizzaApp.DTO.Requests;

public class AddToCartRequest
{
    public Guid PizzaId { get; set; }
    public int Quantity { get; set; }
}
