import { useQuery, useMutation, useQueryClient } from '@tanstack/vue-query'
import { computed, ref } from 'vue'
import orderService from '../services/orderService'

export function useAdminOrders() {
  const queryClient = useQueryClient()
  const statusFilter = ref(null)

  // Fetch all orders with optional status filter
  const {
    data: orders,
    isLoading,
    isError,
    error,
    refetch
  } = useQuery({
    queryKey: ['admin-orders', statusFilter],
    queryFn: () => orderService.getAllOrders(statusFilter.value),
    staleTime: 1000 * 30, // 30 seconds (more frequent updates for admin)
  })

  // Fetch order statistics
  const {
    data: statistics,
    isLoading: isLoadingStats,
    refetch: refetchStats
  } = useQuery({
    queryKey: ['order-statistics'],
    queryFn: orderService.getOrderStatistics,
    staleTime: 1000 * 30, // 30 seconds
  })

  // Update order status mutation
  const updateStatusMutation = useMutation({
    mutationFn: ({ orderId, status }) => orderService.updateOrderStatus(orderId, status),
    onSuccess: () => {
      // Invalidate orders and statistics queries
      queryClient.invalidateQueries({ queryKey: ['admin-orders'] })
      queryClient.invalidateQueries({ queryKey: ['order-statistics'] })
      queryClient.invalidateQueries({ queryKey: ['admin-order'] })
    },
  })

  // Helper functions
  const setStatusFilter = (status) => {
    statusFilter.value = status
  }

  const clearFilter = () => {
    statusFilter.value = null
  }

  const updateOrderStatus = async (orderId, status) => {
    return updateStatusMutation.mutateAsync({ orderId, status })
  }

  return {
    // Data
    orders: computed(() => orders.value || []),
    statistics: computed(() => statistics.value || {}),
    statusFilter,
    
    // Loading states
    isLoading,
    isLoadingStats,
    isError,
    error,
    isUpdatingStatus: computed(() => updateStatusMutation.isPending),
    
    // Actions
    setStatusFilter,
    clearFilter,
    updateOrderStatus,
    refetch,
    refetchStats,
  }
}

/**
 * Hook for fetching a single order by ID (admin view)
 */
export function useAdminOrder(orderId) {
  const queryClient = useQueryClient()

  const {
    data: order,
    isLoading,
    isError,
    error,
    refetch
  } = useQuery({
    queryKey: ['admin-order', orderId],
    queryFn: () => orderService.getOrderDetails(orderId.value || orderId),
    enabled: computed(() => !!(orderId.value || orderId)),
    staleTime: 1000 * 30, // 30 seconds
  })

  // Update order status mutation
  const updateStatusMutation = useMutation({
    mutationFn: (status) => orderService.updateOrderStatus(orderId.value || orderId, status),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-order', orderId] })
      queryClient.invalidateQueries({ queryKey: ['admin-orders'] })
      queryClient.invalidateQueries({ queryKey: ['order-statistics'] })
    },
  })

  const updateOrderStatus = async (status) => {
    return updateStatusMutation.mutateAsync(status)
  }

  return {
    order,
    isLoading,
    isError,
    error,
    isUpdatingStatus: computed(() => updateStatusMutation.isPending),
    updateOrderStatus,
    refetch,
  }
}
