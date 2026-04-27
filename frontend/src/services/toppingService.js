import api from './api'

export const toppingService = {
  /**
   * Get all available toppings
   * @returns {Promise} API response with array of toppings
   */
  getAllToppings: () => {
    return api.get('/toppings')
  }
}
