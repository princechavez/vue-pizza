using Microsoft.EntityFrameworkCore;
using PizzaApp.Data.Context;
using PizzaApp.Data.Entities;
using PizzaApp.DTO.Requests;
using PizzaApp.DTO.Responses;
using PizzaApp.Service.Interfaces;

namespace PizzaApp.Service.Services;

public class OrderService : IOrderService
{
    private readonly PizzaAppDbContext _context;

    public OrderService(PizzaAppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto?> CheckoutAsync(Guid userId, CheckoutRequest request)
    {
        // Get user's cart with items
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || !cart.CartItems.Any())
            return null;

        // Calculate total price
        decimal totalPrice = 0;
        var orderItems = new List<OrderItem>();

        foreach (var cartItem in cart.CartItems)
        {
            var pizzaPrice = cartItem.Pizza.BasePrice + 
                           cartItem.Pizza.PizzaToppings.Sum(pt => pt.Topping.Price);
            
            orderItems.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                PizzaId = cartItem.PizzaId,
                Quantity = cartItem.Quantity,
                PriceAtOrder = pizzaPrice
            });

            totalPrice += pizzaPrice * cartItem.Quantity;
        }

        // Create order
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TotalPrice = totalPrice,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId.ToString(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId.ToString()
        };

        order.OrderItems = orderItems;
        _context.Orders.Add(order);

        // Clear cart
        _context.CartItems.RemoveRange(cart.CartItems);

        await _context.SaveChangesAsync();

        // Load order with all related data for response
        var createdOrder = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        return MapToOrderDto(createdOrder!);
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(Guid userId)
    {
        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapToOrderDto).ToList();
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid userId, Guid orderId)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        return order == null ? null : MapToOrderDto(order);
    }

    public async Task<List<OrderSummaryDto>> GetAllOrdersAsync(string? status = null)
    {
        var query = _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(o => new OrderSummaryDto
        {
            Id = o.Id,
            UserEmail = o.User.Email,
            UserName = $"{o.User.FirstName} {o.User.LastName}",
            TotalPrice = o.TotalPrice,
            Status = o.Status,
            ItemCount = o.OrderItems.Count,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt
        }).ToList();
    }

    public async Task<OrderDto?> GetOrderDetailsByIdAsync(Guid orderId)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        return order == null ? null : MapToOrderDto(order);
    }

    public async Task<OrderDto?> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusRequest request)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Pizza)
                    .ThenInclude(p => p.PizzaToppings)
                        .ThenInclude(pt => pt.Topping)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
            return null;

        order.Status = request.Status;
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = "Admin"; // This should ideally come from the authenticated user

        await _context.SaveChangesAsync();

        return MapToOrderDto(order);
    }

    public async Task<Dictionary<string, int>> GetOrderStatisticsAsync()
    {
        var statistics = await _context.Orders
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return statistics.ToDictionary(s => s.Status, s => s.Count);
    }

    private OrderDto MapToOrderDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            UserEmail = order.User.Email,
            UserName = $"{order.User.FirstName} {order.User.LastName}",
            TotalPrice = order.TotalPrice,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Items = order.OrderItems.Select(oi =>
            {
                var pizzaPrice = oi.Pizza.BasePrice + 
                               oi.Pizza.PizzaToppings.Sum(pt => pt.Topping.Price);
                
                return new OrderItemDto
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    Pizza = new PizzaDto
                    {
                        Id = oi.Pizza.Id,
                        Name = oi.Pizza.Name,
                        Description = oi.Pizza.Description,
                        BasePrice = oi.Pizza.BasePrice,
                        ComputedPrice = pizzaPrice
                    },
                    Quantity = oi.Quantity,
                    PriceAtOrder = oi.PriceAtOrder,
                    Subtotal = oi.PriceAtOrder * oi.Quantity
                };
            }).ToList()
        };
    }
}
