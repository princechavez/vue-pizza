namespace PizzaApp.DTO.Responses;

public class PizzaDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public decimal ComputedPrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
