using Microsoft.AspNetCore.Mvc;
using PizzaApp.Service.Interfaces;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ToppingsController : ControllerBase
{
    private readonly IToppingService _toppingService;

    public ToppingsController(IToppingService toppingService)
    {
        _toppingService = toppingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var toppings = await _toppingService.GetAllToppingsAsync();
        return Ok(toppings);
    }
}
