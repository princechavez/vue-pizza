using PizzaApp.DTO.Requests;
using PizzaApp.DTO.Responses;

namespace PizzaApp.Service.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}
