using Microsoft.EntityFrameworkCore;
using PizzaApp.Data.Context;
using PizzaApp.Data.Entities;
using PizzaApp.DTO.Requests;
using PizzaApp.DTO.Responses;
using PizzaApp.Service.Interfaces;

namespace PizzaApp.Service.Services;

public class CartService : ICartService
{
    private readonly PizzaAppDbContext _context;

    public CartService(PizzaAppDbContext context)
    {
        _context = context;
    }

    public async Task<CartDto?> GetUserCartAsync(Guid userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            // Create cart if it doesn't exist
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId.ToString(),
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = userId.ToString()
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return MapToCartDto(cart);
    }

    public async Task<CartDto?> AddToCartAsync(Guid userId, AddToCartRequest request)
    {
        // Validate pizza exists
        var pizza = await _context.Pizzas
            .Include(p => p.PizzaToppings)
                .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(p => p.Id == request.PizzaId);
        
        if (pizza == null)
            return null;

        // Get or create cart
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId.ToString(),
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = userId.ToString()
            };
            _context.Carts.Add(cart);
        }

        // Check if pizza already in cart
        var existingItem = cart.CartItems.FirstOrDefault(ci => ci.PizzaId == request.PizzaId);
        
        if (existingItem != null)
        {
            // Update quantity
            existingItem.Quantity += request.Quantity;
        }
        else
        {
            // Add new item
            var cartItem = new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                PizzaId = request.PizzaId,
                Quantity = request.Quantity
            };
            cart.CartItems.Add(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        cart.UpdatedBy = userId.ToString();
        await _context.SaveChangesAsync();

        // Reload cart with all includes
        cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(c => c.Id == cart.Id);

        return MapToCartDto(cart!);
    }

    public async Task<CartDto?> UpdateCartItemAsync(Guid userId, Guid cartItemId, UpdateCartItemRequest request)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
            return null;

        var cartItem = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
        if (cartItem == null)
            return null;

        if (request.Quantity <= 0)
        {
            cart.CartItems.Remove(cartItem);
            _context.CartItems.Remove(cartItem);
        }
        else
        {
            cartItem.Quantity = request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        cart.UpdatedBy = userId.ToString();
        await _context.SaveChangesAsync();

        return MapToCartDto(cart);
    }

    public async Task<bool> RemoveCartItemAsync(Guid userId, Guid cartItemId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
            return false;

        var cartItem = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
        if (cartItem == null)
            return false;

        cart.CartItems.Remove(cartItem);
        _context.CartItems.Remove(cartItem);
        
        cart.UpdatedAt = DateTime.UtcNow;
        cart.UpdatedBy = userId.ToString();
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ClearCartAsync(Guid userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
            return false;

        _context.CartItems.RemoveRange(cart.CartItems);
        cart.UpdatedAt = DateTime.UtcNow;
        cart.UpdatedBy = userId.ToString();
        await _context.SaveChangesAsync();

        return true;
    }

    private CartDto MapToCartDto(Cart cart)
    {
        var items = cart.CartItems.Select(ci =>
        {
            var pizzaPrice = ci.Pizza.BasePrice + ci.Pizza.PizzaToppings.Sum(pt => pt.Topping.Price);
            
            return new CartItemDto
            {
                Id = ci.Id,
                CartId = ci.CartId,
                Pizza = new PizzaDto
                {
                    Id = ci.Pizza.Id,
                    Name = ci.Pizza.Name,
                    Description = ci.Pizza.Description,
                    BasePrice = ci.Pizza.BasePrice,
                    ComputedPrice = pizzaPrice
                },
                Quantity = ci.Quantity,
                Subtotal = pizzaPrice * ci.Quantity
            };
        }).ToList();

        return new CartDto
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Items = items,
            TotalPrice = items.Sum(i => i.Subtotal),
            TotalItems = items.Sum(i => i.Quantity)
        };
    }
}
