using Microsoft.EntityFrameworkCore;
using PizzaApp.Data.Context;
using PizzaApp.DTO.Responses;
using PizzaApp.Service.Interfaces;

namespace PizzaApp.Service.Services;

public class PizzaService : IPizzaService
{
    private readonly PizzaAppDbContext _context;

    public PizzaService(PizzaAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PizzaDto>> GetAllPizzasAsync()
    {
        return await _context.Pizzas
            .Include(p => p.PizzaToppings)
            .ThenInclude(pt => pt.Topping)
            .Select(p => new PizzaDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                BasePrice = p.BasePrice,
                ComputedPrice = p.BasePrice + p.PizzaToppings.Sum(pt => pt.Topping.Price),
                ImageUrl = p.ImageUrl
            })
            .ToListAsync();
    }

    public async Task<PizzaDetailDto?> GetPizzaByIdAsync(Guid id)
    {
        var pizza = await _context.Pizzas
            .Include(p => p.PizzaToppings)
            .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pizza == null)
            return null;

        return new PizzaDetailDto
        {
            Id = pizza.Id,
            Name = pizza.Name,
            Description = pizza.Description,
            BasePrice = pizza.BasePrice,
            ImageUrl = pizza.ImageUrl,
            Toppings = pizza.PizzaToppings.Select(pt => new ToppingDto
            {
                Id = pt.Topping.Id,
                Name = pt.Topping.Name,
                Description = pt.Topping.Description,
                Price = pt.Topping.Price
            }).ToList(),
            ComputedPrice = pizza.BasePrice + pizza.PizzaToppings.Sum(pt => pt.Topping.Price)
        };
    }
}
