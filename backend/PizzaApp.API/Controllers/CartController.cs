using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaApp.DTO.Requests;
using PizzaApp.Service.Interfaces;
using System.Security.Claims;

namespace PizzaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly ILogger<CartController> _logger;

    public CartController(ICartService cartService, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    // This method gets the user ID from the JWT token
    // It's a private method that's used by other methods in this controller
    // to extract the user's unique identifier from the authentication claims
    private Guid GetUserId()
    {
        // First, we try to find the NameIdentifier claim in the User object
        // The User object comes from the JWT token that was validated
        // We use the null-conditional operator (?.) to safely access the Value property
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        // Now we need to check if the claim exists and if it's a valid GUID
        // We check for null or empty string first
        // Then we try to parse it as a GUID using TryParse
        // The out parameter gives us the parsed userId if successful
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            // If we get here, something is wrong with the token
            // So we throw an exception to indicate unauthorized access
            throw new UnauthorizedAccessException("Invalid user ID in token");
        }
        
        // If everything is OK, we return the parsed userId
        // This will be used by the calling method
        return userId;
    }

    /// <summary>
    /// Get current user's cart
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        try
        {
            var userId = GetUserId();
            var cart = await _cartService.GetUserCartAsync(userId);

            if (cart == null)
            {
                return Ok(new { items = new List<object>(), totalPrice = 0, totalItems = 0 });
            }

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cart");
            return StatusCode(500, new { message = "An error occurred while getting the cart" });
        }
    }

    /// <summary>
    /// Add pizza to cart
    /// </summary>
    // POST endpoint for adding items to the shopping cart
    // This accepts a request body with pizza ID and quantity
    // Returns the updated cart or an error message
    [HttpPost("items")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        // We wrap everything in a try-catch block to handle errors
        try
        {
            // Step 1: Get the current user's ID from the JWT token
            // This calls our private GetUserId() method defined above
            var userId = GetUserId();
            
            // Step 2: Call the cart service to add the item
            // We pass the userId and the request object
            // The service will handle the business logic
            // This is an async operation so we use await
            var cart = await _cartService.AddToCartAsync(userId, request);

            // Step 3: Check if the operation was successful
            // If cart is null, it means something went wrong
            // Probably the pizza doesn't exist in the database
            if (cart == null)
            {
                // Return a 400 Bad Request with an error message
                // We use an anonymous object for the response body
                return BadRequest(new { message = "Failed to add item to cart. Pizza may not exist." });
            }

            // Step 4: If everything went well, return the cart
            // This returns a 200 OK response with the cart data
            return Ok(cart);
        }
        // Catch block for authorization errors
        // This happens if GetUserId() throws
        catch (UnauthorizedAccessException ex)
        {
            // Return 401 Unauthorized with the exception message
            return Unauthorized(new { message = ex.Message });
        }
        // Catch block for any other errors
        // This is a generic catch-all for unexpected errors
        catch (Exception ex)
        {
            // Return 500 Internal Server Error
            // We don't expose the actual error details to the client for security
            return StatusCode(500, new { message = "An error occurred while adding to cart" });
        }
    }

    /// <summary>
    /// Update cart item quantity
    /// </summary>
    [HttpPut("items/{cartItemId}")]
    public async Task<IActionResult> UpdateCartItem(Guid cartItemId, [FromBody] UpdateCartItemRequest request)
    {
        try
        {
            var userId = GetUserId();
            var cart = await _cartService.UpdateCartItemAsync(userId, cartItemId, request);

            if (cart == null)
            {
                return NotFound(new { message = "Cart item not found" });
            }

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cart item");
            return StatusCode(500, new { message = "An error occurred while updating cart item" });
        }
    }

    /// <summary>
    /// Remove item from cart
    /// </summary>
    // DELETE endpoint to remove a single item from the cart
    // Takes the cart item ID as a route parameter
    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveCartItem(Guid cartItemId)
    {
        // Start of try block for error handling
        try
        {
            // Get the user ID from the token
            var userId = GetUserId();
            
            // Call the service method to remove the item
            // This returns a boolean - true if successful, false if not found
            var success = await _cartService.RemoveCartItemAsync(userId, cartItemId);

            // Check the success flag
            // If it's false, the item wasn't found
            if (!success)
            {
                // Return 404 Not Found status
                return NotFound(new { message = "Cart item not found" });
            }

            // If we get here, the item was successfully removed
            // Return 200 OK with a success message
            return Ok(new { message = "Item removed from cart" });
        }
        // Handle unauthorized access
        catch (UnauthorizedAccessException ex)
        {
            // Return 401 status
            return Unauthorized(new { message = ex.Message });
        }
        // Handle all other exceptions
        catch (Exception ex)
        {
            // Log the error using the logger
            _logger.LogError(ex, "Error removing cart item");
            // Return 500 status
            return StatusCode(500, new { message = "An error occurred while removing cart item" });
        }
    }

    /// <summary>
    /// Clear entire cart
    /// </summary>
    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCart()
    {
        try
        {
            var userId = GetUserId();
            var success = await _cartService.ClearCartAsync(userId);

            if (!success)
            {
                return NotFound(new { message = "Cart not found" });
            }

            return Ok(new { message = "Cart cleared successfully" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cart");
            return StatusCode(500, new { message = "An error occurred while clearing cart" });
        }
    }
}
