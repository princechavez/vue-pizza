using PizzaApp.DTO.Responses;

namespace PizzaApp.Service.Interfaces;

public interface IToppingService
{
    Task<IEnumerable<ToppingDto>> GetAllToppingsAsync();
}
