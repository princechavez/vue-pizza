import api from './api'

export const authService = {
  /**
   * Register a new user
   * @param {Object} data - Registration data
   * @param {string} data.email - User email
   * @param {string} data.password - User password
   * @param {string} data.firstName - User first name
   * @param {string} data.lastName - User last name
   * @returns {Promise} API response
   */
  register: (data) => {
    return api.post('/auth/register', data)
  },

  /**
   * Login user
   * @param {Object} credentials - Login credentials
   * @param {string} credentials.email - User email
   * @param {string} credentials.password - User password
   * @returns {Promise} API response with token
   */
  login: (credentials) => {
    return api.post('/auth/login', credentials)
  },

  /**
   * Logout user (client-side only)
   */
  logout: () => {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
  },

  /**
   * Get current user from localStorage
   * @returns {Object|null} User object or null
   */
  getCurrentUser: () => {
    try {
      const userJson = localStorage.getItem('user')
      if (!userJson || userJson === 'undefined' || userJson === 'null') {
        return null
      }
      return JSON.parse(userJson)
    } catch (error) {
      console.error('Error parsing user from localStorage:', error)
      return null
    }
  },

  /**
   * Get JWT token from localStorage
   * @returns {string|null} JWT token or null
   */
  getToken: () => {
    return localStorage.getItem('token')
  },

  /**
   * Check if user is authenticated
   * @returns {boolean} True if user is authenticated
   */
  isAuthenticated: () => {
    return !!localStorage.getItem('token')
  }
}
