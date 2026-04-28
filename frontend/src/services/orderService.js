import api from './api'

const orderService = {
  // Customer endpoints
  
  /**
   * Create order from cart (checkout)
   * @param {string} notes - Optional notes for the order
   */
  async checkout(notes = '') {
    const response = await api.post('/orders/checkout', {
      notes
    })
    return response.data
  },

  /**
   * Get current user's orders
   */
  async getMyOrders() {
    const response = await api.get('/orders/my-orders')
    return response.data
  },

  /**
   * Get specific order details for current user
   * @param {string} orderId - Order ID
   */
  async getMyOrderById(orderId) {
    const response = await api.get(`/orders/my-orders/${orderId}`)
    return response.data
  },

  // Admin endpoints
  
  /**
   * Get all orders (Admin/Staff only)
   * @param {string} status - Optional status filter
   */
  async getAllOrders(status = null) {
    const params = status ? { status } : {}
    const response = await api.get('/orders/admin/all', { params })
    return response.data
  },

  /**
   * Get order details by ID (Admin/Staff only)
   * @param {string} orderId - Order ID
   */
  async getOrderDetails(orderId) {
    const response = await api.get(`/orders/admin/${orderId}`)
    return response.data
  },

  /**
   * Update order status (Admin/Staff only)
   * @param {string} orderId - Order ID
   * @param {string} status - New status
   */
  async updateOrderStatus(orderId, status) {
    const response = await api.put(`/orders/admin/${orderId}/status`, {
      status
    })
    return response.data
  },

  /**
   * Get order statistics (Admin/Staff only)
   */
  async getOrderStatistics() {
    const response = await api.get('/orders/admin/statistics')
    return response.data
  }
}

export default orderService
