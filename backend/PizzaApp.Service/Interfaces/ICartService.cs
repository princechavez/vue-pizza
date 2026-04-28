using PizzaApp.DTO.Requests;
using PizzaApp.DTO.Responses;

namespace PizzaApp.Service.Interfaces;

public interface ICartService
{
    Task<CartDto?> GetUserCartAsync(Guid userId);
    Task<CartDto?> AddToCartAsync(Guid userId, AddToCartRequest request);
    Task<CartDto?> UpdateCartItemAsync(Guid userId, Guid cartItemId, UpdateCartItemRequest request);
    Task<bool> RemoveCartItemAsync(Guid userId, Guid cartItemId);
    Task<bool> ClearCartAsync(Guid userId);
    Task<List<CartDto>> GetAllCartsAsync();
}
