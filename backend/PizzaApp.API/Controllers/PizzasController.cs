using Microsoft.AspNetCore.Mvc;
using PizzaApp.Service.Interfaces;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzasController : ControllerBase
{
    private readonly IPizzaService _pizzaService;

    public PizzasController(IPizzaService pizzaService)
    {
        _pizzaService = pizzaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pizzas = await _pizzaService.GetAllPizzasAsync();
        return Ok(pizzas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var pizza = await _pizzaService.GetPizzaByIdAsync(id);
        
        if (pizza == null)
            return NotFound(new { message = "Pizza not found" });

        return Ok(pizza);
    }
}
