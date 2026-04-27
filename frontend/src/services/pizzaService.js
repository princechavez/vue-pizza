import api from './api'

export const pizzaService = {
  /**
   * Get all pizzas
   * @returns {Promise} API response with array of pizzas
   */
  getAllPizzas: () => {
    return api.get('/pizzas')
  },

  /**
   * Get pizza by ID with details
   * @param {string} id - Pizza ID (GUID)
   * @returns {Promise} API response with pizza details
   */
  getPizzaById: (id) => {
    return api.get(`/pizzas/${id}`)
  }
}
