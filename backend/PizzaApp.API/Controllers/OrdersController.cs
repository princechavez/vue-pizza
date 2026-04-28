using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaApp.Data.Context;
using PizzaApp.DTO.Requests;
using PizzaApp.DTO.Responses;
using PizzaApp.Service.Interfaces;
using System.Security.Claims;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly PizzaAppDbContext _context;
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(PizzaAppDbContext context, IOrderService orderService, ILogger<OrdersController> logger)
    {
        _context = context;
        _orderService = orderService;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user ID in token");
        }
        return userId;
    }

    private string? GetUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value;
    }

    #region Customer Endpoints

    /// <summary>
    /// Create order from cart (checkout)
    /// </summary>
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        try
        {
            var userId = GetUserId();
            var order = await _orderService.CheckoutAsync(userId, request);

            if (order == null)
            {
                return BadRequest(new { message = "Failed to create order. Cart may be empty." });
            }

            return Ok(order);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred during checkout" });
        }
    }

    /// <summary>
    /// Get current user's orders
    /// </summary>
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        try
        {
            var userId = GetUserId();
            var orders = await _orderService.GetUserOrdersAsync(userId);
            return Ok(orders);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user orders");
            return StatusCode(500, new { message = "An error occurred while getting orders" });
        }
    }

    /// <summary>
    /// Get specific order details for current user
    /// </summary>
    [HttpGet("my-orders/{orderId}")]
    public async Task<IActionResult> GetMyOrderById(Guid orderId)
    {
        try
        {
            var userId = GetUserId();
            var order = await _orderService.GetOrderByIdAsync(userId, orderId);

            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            return Ok(order);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order details");
            return StatusCode(500, new { message = "An error occurred while getting order details" });
        }
    }

    #endregion

    #region Admin Endpoints

    /// <summary>
    /// Get all orders (Admin/Staff only) with optional status filter
    /// </summary>
    [HttpGet("admin/all")]
    [Authorize(Policy = "StaffPolicy")]
    public async Task<IActionResult> GetAllOrders([FromQuery] string? status = null)
    {
        var allOrders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Pizza)
            .ToListAsync();
        
        var filteredOrders = allOrders;
        if (!string.IsNullOrEmpty(status))
        {
            filteredOrders = allOrders.Where(o => o.Status == status).ToList();
        }
        
        var result = filteredOrders.Select(o => new OrderSummaryDto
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
        
        return Ok(result);
    }

    /// <summary>
    /// Get order details by ID (Admin/Staff only)
    /// </summary>
    [HttpGet("admin/{orderId}")]
    [Authorize(Policy = "StaffPolicy")]
    public async Task<IActionResult> GetOrderDetails(Guid orderId)
    {
        try
        {
            var order = await _orderService.GetOrderDetailsByIdAsync(orderId);

            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order details");
            return StatusCode(500, new { message = "An error occurred while getting order details" });
        }
    }

    /// <summary>
    /// Update order status (Admin/Staff only)
    /// </summary>
    [HttpPut("admin/{orderId}/status")]
    [Authorize(Policy = "StaffPolicy")]
    public async Task<IActionResult> UpdateOrderStatus(Guid orderId, [FromBody] UpdateOrderStatusRequest request)
    {
        var order = await _orderService.UpdateOrderStatusAsync(orderId, request);

        if (order == null)
        {
            return NotFound(new { message = "Order not found or invalid status transition" });
        }

        return Ok(order);
    }

    /// <summary>
    /// Get order statistics (Admin/Staff only)
    /// </summary>
    [HttpGet("admin/statistics")]
    [Authorize(Policy = "StaffPolicy")]
    public async Task<IActionResult> GetStatistics()
    {
        try
        {
            var statistics = await _orderService.GetOrderStatisticsAsync();
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order statistics");
            return StatusCode(500, new { message = "An error occurred while getting statistics" });
        }
    }

    /// <summary>
    /// Generate random description text (Demo endpoint)
    /// </summary>
    [HttpGet("{id}/generate-description")]
    [Authorize(Policy = "StaffPolicy")]
    public async Task<IActionResult> GenerateDescription(Guid id)
    {
        var httpClient = new HttpClient();
        
        try
        {
            var response = await httpClient.GetAsync("https://loripsum.net/api/1/short/plaintext");
            
            if (!response.IsSuccessStatusCode)
                return StatusCode(500, new { message = "Failed to generate description" });
                
            var description = await response.Content.ReadAsStringAsync();
            
            return Ok(new { description = description.Trim() });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error calling external API" });
        }
    }

    #endregion
}
