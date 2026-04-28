import api from './api'

const cartService = {
  /**
   * Get current user's cart
   */
  async getCart() {
    const response = await api.get('/cart')
    return response.data
  },

  /**
   * Add pizza to cart
   * @param {string} pizzaId - Pizza ID
   * @param {number} quantity - Quantity to add
   */
  async addToCart(pizzaId, quantity = 1) {
    const response = await api.post('/cart/items', {
      pizzaId,
      quantity
    })
    return response.data
  },

  /**
   * Update cart item quantity
   * @param {string} cartItemId - Cart item ID
   * @param {number} quantity - New quantity
   */
  async updateCartItem(cartItemId, quantity) {
    const response = await api.put(`/cart/items/${cartItemId}`, {
      quantity
    })
    return response.data
  },

  /**
   * Remove item from cart
   * @param {string} cartItemId - Cart item ID to remove
   */
  async removeCartItem(cartItemId) {
    const response = await api.delete(`/cart/items/${cartItemId}`)
    return response.data
  },

  /**
   * Clear entire cart
   */
  async clearCart() {
    const response = await api.delete('/cart/clear')
    return response.data
  }
}

export default cartService
