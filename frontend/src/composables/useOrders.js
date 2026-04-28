import { useQuery, useMutation, useQueryClient } from '@tanstack/vue-query'
import { computed } from 'vue'
import orderService from '../services/orderService'
import { useAuth } from './useAuth'

export function useOrders() {
  const queryClient = useQueryClient()
  const { isAuthenticated } = useAuth()

  // Fetch user's orders
  const {
    data: orders,
    isLoading,
    isError,
    error,
    refetch
  } = useQuery({
    queryKey: ['my-orders'],
    queryFn: orderService.getMyOrders,
    enabled: isAuthenticated,
    staleTime: 1000 * 60 * 2, // 2 minutes
  })

  // Checkout mutation
  const checkoutMutation = useMutation({
    mutationFn: (notes) => orderService.checkout(notes),
    onSuccess: () => {
      // Invalidate both cart and orders queries
      queryClient.invalidateQueries({ queryKey: ['cart'] })
      queryClient.invalidateQueries({ queryKey: ['my-orders'] })
    },
  })

  // Helper function
  const checkout = async (notes = '') => {
    return checkoutMutation.mutateAsync(notes)
  }

  return {
    // Data
    orders: computed(() => orders.value || []),
    
    // Loading states
    isLoading,
    isError,
    error,
    isCheckingOut: computed(() => checkoutMutation.isPending),
    
    // Actions
    checkout,
    refetch,
  }
}

/**
 * Hook for fetching a single order by ID
 */
export function useOrder(orderId) {
  const { isAuthenticated } = useAuth()

  const {
    data: order,
    isLoading,
    isError,
    error,
    refetch
  } = useQuery({
    queryKey: ['my-order', orderId],
    queryFn: () => orderService.getMyOrderById(orderId.value || orderId),
    enabled: computed(() => isAuthenticated.value && !!(orderId.value || orderId)),
    staleTime: 1000 * 60 * 2, // 2 minutes
  })

  return {
    order,
    isLoading,
    isError,
    error,
    refetch,
  }
}
