<template>
  <div class="bg-white rounded-lg shadow-md overflow-hidden hover:shadow-xl transition-shadow duration-300">
    <div
      @click="$emit('click')"
      class="cursor-pointer"
    >
      <img
        :src="pizza.imageUrl || pizzaImage"
        :alt="pizza.name"
        class="w-full h-48 object-cover"
      />
    </div>
    
    <div class="p-4">
      <h3
        @click="$emit('click')"
        class="text-xl font-bold text-gray-900 mb-2 cursor-pointer hover:text-primary-600 transition-colors"
      >
        {{ pizza.name }}
      </h3>
      
      <p class="text-gray-600 text-sm mb-4 line-clamp-2">
        {{ pizza.description }}
      </p>

      <!-- Toppings Preview -->
      <div v-if="pizza.toppings && pizza.toppings.length > 0" class="mb-4">
        <div class="flex flex-wrap gap-1">
          <span
            v-for="topping in pizza.toppings.slice(0, 3)"
            :key="topping.id"
            class="text-xs bg-gray-100 text-gray-700 px-2 py-1 rounded"
          >
            {{ topping.name }}
          </span>
          <span
            v-if="pizza.toppings.length > 3"
            class="text-xs bg-gray-100 text-gray-700 px-2 py-1 rounded"
          >
            +{{ pizza.toppings.length - 3 }} more
          </span>
        </div>
      </div>
      
      <div class="flex items-center justify-between">
        <span class="text-2xl font-bold text-primary-600">
          ${{ (pizza.computedPrice || pizza.basePrice || 0).toFixed(2) }}
        </span>
        
        <button
          v-if="isAuthenticated"
          @click="handleAddToCart"
          :disabled="isAddingToCart"
          class="px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
        >
          <svg v-if="!isAddingToCart" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
          </svg>
          <div v-else class="w-5 h-5 border-2 border-white border-t-transparent rounded-full animate-spin"></div>
          <span>{{ isAddingToCart ? 'Adding...' : 'Add to Cart' }}</span>
        </button>
        
        <button
          v-else
          @click="router.push('/login')"
          class="px-4 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition-colors"
        >
          Login to Order
        </button>
      </div>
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

defineEmits(['click'])

const router = useRouter()
const { isAuthenticated } = useAuth()
const { addToCart } = useCart()

const isAddingToCart = ref(false)

// Pizza images from Unsplash
const pizzaImages = {
  'Margherita': 'https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=400&h=300&fit=crop',
  'Pepperoni': 'https://images.unsplash.com/photo-1628840042765-356cda07504e?w=400&h=300&fit=crop',
  'Hawaiian': 'https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=400&h=300&fit=crop',
  'Meat Lovers': 'https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?w=400&h=300&fit=crop',
  'Veggie Supreme': 'https://images.unsplash.com/photo-1571997478779-2adcbbe9ab2f?w=400&h=300&fit=crop'
}

const pizzaImage = computed(() => {
  return pizzaImages[props.pizza.name] || 'https://images.unsplash.com/photo-1513104890138-7c749659a591?w=400&h=300&fit=crop'
})

const handleAddToCart = async () => {
  isAddingToCart.value = true
  try {
    await addToCart(props.pizza.id, 1)
    // Show success feedback (you could use a toast notification here)
    alert('Pizza added to cart!')
  } catch (error) {
    console.error('Failed to add to cart:', error)
    alert('Failed to add to cart. Please try again.')
  } finally {
    isAddingToCart.value = false
  }
}
</script>
