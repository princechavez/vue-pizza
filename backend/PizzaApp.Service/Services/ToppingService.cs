using Microsoft.EntityFrameworkCore;
using PizzaApp.Data.Context;
using PizzaApp.DTO.Responses;
using PizzaApp.Service.Interfaces;

namespace PizzaApp.Service.Services;

public class ToppingService : IToppingService
{
    private readonly PizzaAppDbContext _context;

    public ToppingService(PizzaAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ToppingDto>> GetAllToppingsAsync()
    {
        return await _context.Toppings
            .Select(t => new ToppingDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                Price = t.Price
            })
            .ToListAsync();
    }
}
