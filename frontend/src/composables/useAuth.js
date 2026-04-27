import { ref, computed } from 'vue'
import { useMutation } from '@tanstack/vue-query'
import { useRouter } from 'vue-router'
import { authService } from '../services/authService'

export function useAuth() {
  const router = useRouter()
  const user = ref(authService.getCurrentUser())
  const isAuthenticated = computed(() => authService.isAuthenticated())

  // Login mutation
  const loginMutation = useMutation({
    mutationFn: (credentials) => authService.login(credentials),
    onSuccess: (response) => {
      const { token, user: userData } = response.data
      localStorage.setItem('token', token)
      localStorage.setItem('user', JSON.stringify(userData))
      user.value = userData
      router.push('/')
    },
    onError: (error) => {
      console.error('Login failed:', error)
      throw error
    }
  })

  // Register mutation
  const registerMutation = useMutation({
    mutationFn: (data) => authService.register(data),
    onSuccess: (response) => {
      const { token, user: userData } = response.data
      localStorage.setItem('token', token)
      localStorage.setItem('user', JSON.stringify(userData))
      user.value = userData
      router.push('/')
    },
    onError: (error) => {
      console.error('Registration failed:', error)
      throw error
    }
  })

  // Logout function
  const logout = () => {
    authService.logout()
    user.value = null
    router.push('/login')
  }

  return {
    user,
    isAuthenticated,
    login: loginMutation.mutate,
    loginMutation,
    register: registerMutation.mutate,
    registerMutation,
    logout
  }
}
