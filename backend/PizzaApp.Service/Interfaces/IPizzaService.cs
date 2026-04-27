using PizzaApp.DTO.Responses;

namespace PizzaApp.Service.Interfaces;

public interface IPizzaService
{
    Task<IEnumerable<PizzaDto>> GetAllPizzasAsync();
    Task<PizzaDetailDto?> GetPizzaByIdAsync(Guid id);
}
