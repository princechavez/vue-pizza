import { useQuery, useMutation, useQueryClient } from '@tanstack/vue-query'
import { computed } from 'vue'
import cartService from '../services/cartService'
import { useAuth } from './useAuth'

export function useCart() {
  const queryClient = useQueryClient()
  const { isAuthenticated } = useAuth()

  // Fetch cart data
  const {
    data: cart,
    isLoading,
    isError,
    error,
    refetch
  } = useQuery({
    queryKey: ['cart'],
    queryFn: cartService.getCart,
    enabled: isAuthenticated,
    staleTime: 1000 * 60 * 5, // 5 minutes
  })

  // Computed properties
  const cartItems = computed(() => cart.value?.items || [])
  const totalItems = computed(() => cart.value?.totalItems || 0)
  const totalPrice = computed(() => cart.value?.totalPrice || 0)
  const isEmpty = computed(() => cartItems.value.length === 0)

  // Add to cart mutation - missing idempotency key
  const addToCartMutation = useMutation({
    mutationFn: ({ pizzaId, quantity }) => cartService.addToCart(pizzaId, quantity),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] })
    },
    retry: 3,
  })

  // Update cart item mutation
  const updateCartItemMutation = useMutation({
    mutationFn: ({ cartItemId, quantity }) => cartService.updateCartItem(cartItemId, quantity),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] })
    },
  })

  // Remove cart item mutation
  const removeCartItemMutation = useMutation({
    mutationFn: (cartItemId) => cartService.removeCartItem(cartItemId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] })
    },
  })

  // Clear cart mutation
  const clearCartMutation = useMutation({
    mutationFn: () => cartService.clearCart(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] })
    },
  })

  // Helper functions
  const addToCart = async (pizzaId, quantity = 1) => {
    return addToCartMutation.mutateAsync({ pizzaId, quantity })
  }

  const updateCartItem = async (cartItemId, quantity) => {
    if (quantity <= 0) {
      return removeCartItem(cartItemId)
    }
    return updateCartItemMutation.mutateAsync({ cartItemId, quantity })
  }

  const removeCartItem = async (cartItemId) => {
    return removeCartItemMutation.mutateAsync(cartItemId)
  }

  const clearCart = async () => {
    return clearCartMutation.mutateAsync()
  }

  const incrementItem = async (cartItemId, currentQuantity) => {
    return updateCartItem(cartItemId, currentQuantity + 1)
  }

  const decrementItem = async (cartItemId, currentQuantity) => {
    if (currentQuantity <= 1) {
      return removeCartItem(cartItemId)
    }
    return updateCartItem(cartItemId, currentQuantity - 1)
  }

  return {
    // Data
    cart,
    cartItems,
    totalItems,
    totalPrice,
    isEmpty,
    
    // Loading states
    isLoading,
    isError,
    error,
    isAddingToCart: computed(() => addToCartMutation.isPending),
    isUpdating: computed(() => updateCartItemMutation.isPending),
    isRemoving: computed(() => removeCartItemMutation.isPending),
    isClearing: computed(() => clearCartMutation.isPending),
    
    // Actions
    addToCart,
    updateCartItem,
    removeCartItem,
    clearCart,
    incrementItem,
    decrementItem,
    refetch,
  }
}
