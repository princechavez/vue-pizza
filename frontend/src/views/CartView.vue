<template>
  <div class="min-h-screen bg-gray-50 py-8">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-8">Shopping Cart</h1>

      <!-- Loading State -->
      <div v-if="isLoading" class="text-center py-12">
        <div class="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
        <p class="mt-4 text-gray-600">Loading cart...</p>
      </div>

      <!-- Error State -->
      <div v-else-if="isError" class="bg-red-50 border border-red-200 rounded-lg p-6 text-center">
        <p class="text-red-800">Failed to load cart. Please try again.</p>
        <button
          @click="refetch"
          class="mt-4 px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700"
        >
          Retry
        </button>
      </div>

      <!-- Empty Cart -->
      <div v-else-if="isEmpty" class="text-center py-16">
        <svg
          class="mx-auto h-24 w-24 text-gray-400"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
        >
          <path
            stroke-linecap="round"
            stroke-linejoin="round"
            stroke-width="2"
            d="M3 3h2l.4 2M7 13h10l4-8H5.4M7 13L5.4 5M7 13l-2.293 2.293c-.63.63-.184 1.707.707 1.707H17m0 0a2 2 0 100 4 2 2 0 000-4zm-8 2a2 2 0 11-4 0 2 2 0 014 0z"
          />
        </svg>
        <h2 class="mt-6 text-2xl font-semibold text-gray-900">Your cart is empty</h2>
        <p class="mt-2 text-gray-600">Add some delicious pizzas to get started!</p>
        <router-link
          to="/"
          class="mt-8 inline-block px-6 py-3 bg-primary-600 text-white rounded-lg hover:bg-primary-700 transition-colors"
        >
          Browse Pizzas
        </router-link>
      </div>

      <!-- Cart Content -->
      <div v-else class="lg:grid lg:grid-cols-3 lg:gap-8">
        <!-- Cart Items -->
        <div class="lg:col-span-2 space-y-4">
          <CartItem
            v-for="item in cartItems"
            :key="item.id"
            :item="item"
            :is-updating="isUpdating"
            :is-removing="isRemoving"
            @increment="handleIncrement(item)"
            @decrement="handleDecrement(item)"
            @remove="handleRemove(item)"
          />

          <!-- Clear Cart Button -->
          <button
            @click="handleClearCart"
            :disabled="isClearing"
            class="mt-4 text-red-600 hover:text-red-800 text-sm font-semibold disabled:opacity-50"
          >
            {{ isClearing ? 'Clearing...' : 'Clear Cart' }}
          </button>
        </div>

        <!-- Order Summary -->
        <div class="mt-8 lg:mt-0">
          <CartSummary
            :total-items="totalItems"
            :total-price="totalPrice"
            :is-empty="isEmpty"
            :is-checking-out="isCheckingOut"
            @checkout="handleCheckout"
            @continue-shopping="router.push('/')"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { useCart } from '../composables/useCart'
import { useOrders } from '../composables/useOrders'
import CartItem from '../components/cart/CartItem.vue'
import CartSummary from '../components/cart/CartSummary.vue'

const router = useRouter()

const {
  cartItems,
  totalItems,
  totalPrice,
  isEmpty,
  isLoading,
  isError,
  isUpdating,
  isRemoving,
  isClearing,
  incrementItem,
  decrementItem,
  removeCartItem,
  clearCart,
  refetch
} = useCart()

const { checkout, isCheckingOut } = useOrders()

const handleIncrement = async (item) => {
  try {
    await incrementItem(item.id, item.quantity)
  } catch (error) {
    console.error('Failed to increment item:', error)
  }
}

const handleDecrement = async (item) => {
  try {
    await decrementItem(item.id, item.quantity)
  } catch (error) {
    console.error('Failed to decrement item:', error)
  }
}

const handleRemove = async (item) => {
  try {
    await removeCartItem(item.id)
  } catch (error) {
    console.error('Failed to remove item:', error)
  }
}

const handleClearCart = async () => {
  if (confirm('Are you sure you want to clear your cart?')) {
    try {
      await clearCart()
    } catch (error) {
      console.error('Failed to clear cart:', error)
    }
  }
}

const handleCheckout = async () => {
  try {
    const order = await checkout()
    router.push(`/orders/${order.id}`)
  } catch (error) {
    console.error('Checkout failed:', error)
    alert('Failed to checkout. Please try again.')
  }
}
</script>
