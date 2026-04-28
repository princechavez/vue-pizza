namespace PizzaApp.DTO.Responses;

public class PizzaDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<ToppingDto> Toppings { get; set; } = new();
    public decimal ComputedPrice { get; set; }
}
