using PizzaApp.DTO.Requests;
using PizzaApp.DTO.Responses;

namespace PizzaApp.Service.Interfaces;

public interface IOrderService
{
    // Customer endpoints
    Task<OrderDto?> CheckoutAsync(Guid userId, CheckoutRequest request);
    Task<List<OrderDto>> GetUserOrdersAsync(Guid userId);
    Task<OrderDto?> GetOrderByIdAsync(Guid userId, Guid orderId);

    // Admin endpoints
    Task<List<OrderSummaryDto>> GetAllOrdersAsync(string? status = null);
    Task<OrderDto?> GetOrderDetailsByIdAsync(Guid orderId);
    Task<OrderDto?> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusRequest request);
    Task<Dictionary<string, int>> GetOrderStatisticsAsync();
}
