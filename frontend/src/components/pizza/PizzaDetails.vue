<template>
  <div class="bg-white rounded-lg shadow-lg overflow-hidden max-w-6xl mx-auto">
    <!-- Hero Image -->
    <div class="relative h-96">
      <img
        :src="pizza.imageUrl || pizzaImage"
        :alt="pizza.name"
        class="w-full h-full object-cover"
      />
      <div class="absolute inset-0 bg-gradient-to-b from-black/70 to-black/30 flex items-end">
        <h1 class="text-4xl font-bold text-white p-8 drop-shadow-lg">
          {{ pizza.name }}
        </h1>
      </div>
    </div>

    <!-- Content -->
    <div class="p-6 md:p-8">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-8">
        <!-- Left Column - Description & Toppings -->
        <div class="md:col-span-2">
          <!-- Description -->
          <div class="mb-8">
            <h3 class="text-xl font-bold text-gray-900 mb-3">Description</h3>
            <p class="text-gray-600 leading-relaxed">{{ pizza.description }}</p>
          </div>

          <!-- Toppings -->
          <div>
            <h3 class="text-xl font-bold text-gray-900 mb-4 flex items-center">
              <svg class="w-6 h-6 mr-2 text-primary-600" fill="currentColor" viewBox="0 0 20 20">
                <path d="M10 2a8 8 0 100 16 8 8 0 000-16zM8 9a1 1 0 011-1h2a1 1 0 110 2H9a1 1 0 01-1-1zm0 4a1 1 0 011-1h2a1 1 0 110 2H9a1 1 0 01-1-1z"/>
              </svg>
              Toppings
            </h3>
            <div class="space-y-3">
              <div
                v-for="topping in pizza.toppings"
                :key="topping.id"
                class="flex items-center justify-between p-3 bg-gray-50 rounded-lg"
              >
                <div class="flex items-center gap-3">
                  <svg class="w-5 h-5 text-green-500" fill="currentColor" viewBox="0 0 20 20">
                    <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd" />
                  </svg>
                  <div>
                    <p class="font-semibold text-gray-900">{{ topping.name }}</p>
                    <p class="text-sm text-gray-600">{{ topping.description }}</p>
                  </div>
                </div>
                <span class="text-sm text-gray-500">+${{ topping.price.toFixed(2) }}</span>
              </div>
            </div>
          </div>
        </div>

        <!-- Right Column - Price & Order -->
        <div>
          <div class="sticky top-20 border border-gray-200 rounded-lg p-6 bg-gray-50">
            <h3 class="text-lg font-bold text-gray-900 mb-4">Price Breakdown</h3>
            
            <div class="space-y-2 mb-4">
              <div class="flex justify-between text-sm">
                <span class="text-gray-600">Base Price:</span>
                <span class="font-semibold text-gray-900">${{ pizza.basePrice.toFixed(2) }}</span>
              </div>

              <div class="flex justify-between text-sm">
                <span class="text-gray-600">Toppings:</span>
                <span class="font-semibold text-gray-900">${{ toppingsTotal.toFixed(2) }}</span>
              </div>

              <div class="border-t border-gray-300 pt-2 mt-2">
                <div class="flex justify-between">
                  <span class="text-lg font-bold text-gray-900">Total:</span>
                  <span class="text-2xl font-bold text-primary-600">
                    ${{ pizza.computedPrice.toFixed(2) }}
                  </span>
                </div>
              </div>
            </div>

            <!-- Quantity Selector -->
            <div class="mb-4">
              <label class="block text-sm font-medium text-gray-700 mb-2">Quantity</label>
              <div class="flex items-center gap-3">
                <button
                  @click="decrementQuantity"
                  class="w-10 h-10 flex items-center justify-center rounded-lg border border-gray-300 hover:bg-gray-100 transition-colors"
                >
                  <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 12H4" />
                  </svg>
                </button>
                
                <span class="text-xl font-bold text-gray-900 w-12 text-center">{{ quantity }}</span>
                
                <button
                  @click="incrementQuantity"
                  class="w-10 h-10 flex items-center justify-center rounded-lg border border-gray-300 hover:bg-gray-100 transition-colors"
                >
                  <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
                  </svg>
                </button>
              </div>
            </div>

            <!-- Add to Cart Button -->
            <button
              v-if="isAuthenticated"
              @click="handleAddToCart"
              :disabled="isAddingToCart"
              class="w-full py-3 bg-green-600 text-white rounded-lg font-semibold hover:bg-green-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
            >
              <svg v-if="!isAddingToCart" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 3h2l.4 2M7 13h10l4-8H5.4M7 13L5.4 5M7 13l-2.293 2.293c-.63.63-.184 1.707.707 1.707H17m0 0a2 2 0 100 4 2 2 0 000-4zm-8 2a2 2 0 11-4 0 2 2 0 014 0z" />
              </svg>
              <div v-else class="w-5 h-5 border-2 border-white border-t-transparent rounded-full animate-spin"></div>
              <span>{{ isAddingToCart ? 'Adding...' : 'Add to Cart' }}</span>
            </button>

            <button
              v-else
              @click="router.push('/login')"
              class="w-full py-3 bg-gray-300 text-gray-700 rounded-lg font-semibold hover:bg-gray-400 transition-colors"
            >
              Login to Order
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Footer Actions -->
    <div class="px-6 pb-6 md:px-8">
      <button
        @click="router.push('/')"
        class="flex items-center text-gray-600 hover:text-gray-900 transition-colors"
      >
        <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
        </svg>
        Back to Pizzas
      </button>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuth } from '../../composables/useAuth'
import { useCart } from '../../composables/useCart'

const props = defineProps({
  pizza: {
    type: Object,
    required: true
  }
})

const router = useRouter()
const { isAuthenticated } = useAuth()
const { addToCart } = useCart()

const quantity = ref(1)
const isAddingToCart = ref(false)

// Pizza images from Unsplash
const pizzaImages = {
  'Margherita': 'https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=900&h=400&fit=crop',
  'Pepperoni': 'https://images.unsplash.com/photo-1628840042765-356cda07504e?w=900&h=400&fit=crop',
  'Hawaiian': 'https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=900&h=400&fit=crop',
  'Meat Lovers': 'https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?w=900&h=400&fit=crop',
  'Veggie Supreme': 'https://images.unsplash.com/photo-1571997478779-2adcbbe9ab2f?w=900&h=400&fit=crop'
}

const pizzaImage = computed(() => {
  return pizzaImages[props.pizza.name] || 'https://images.unsplash.com/photo-1513104890138-7c749659a591?w=900&h=400&fit=crop'
})

const toppingsTotal = computed(() => {
  return props.pizza.toppings?.reduce((sum, topping) => sum + topping.price, 0) || 0
})

const incrementQuantity = () => {
  if (quantity.value < 99) {
    quantity.value++
  }
}

const decrementQuantity = () => {
  if (quantity.value > 1) {
    quantity.value--
  }
}

const handleAddToCart = async () => {
  isAddingToCart.value = true
  try {
    await addToCart(props.pizza.id, quantity.value)
    alert(`${quantity.value} ${props.pizza.name} pizza(s) added to cart!`)
    quantity.value = 1 // Reset quantity
  } catch (error) {
    console.error('Failed to add to cart:', error)
    alert('Failed to add to cart. Please try again.')
  } finally {
    isAddingToCart.value = false
  }
}
</script>
