<template>
  <div class="flex gap-4 p-4 bg-white rounded-lg shadow-sm border border-gray-200">
    <!-- Pizza Image -->
    <div class="flex-shrink-0">
      <img
        :src="item.pizza.imageUrl || '/placeholder-pizza.png'"
        :alt="item.pizza.name"
        class="w-24 h-24 object-cover rounded-lg"
      />
    </div>

    <!-- Item Details -->
    <div class="flex-1 min-w-0">
      <h3 class="text-lg font-semibold text-gray-900 truncate">
        {{ item.pizza.name }}
      </h3>
      <p class="text-sm text-gray-600 mt-1 line-clamp-2">
        {{ item.pizza.description }}
      </p>
      <div class="mt-2 flex items-center gap-2">
        <span class="text-sm text-gray-500">Price:</span>
        <span class="text-lg font-bold text-primary-600">
          ${{ item.pizza.price.toFixed(2) }}
        </span>
      </div>
    </div>

    <!-- Quantity Controls -->
    <div class="flex flex-col items-end justify-between">
      <button
        @click="$emit('remove')"
        class="text-red-600 hover:text-red-800 transition-colors"
        :disabled="isRemoving"
      >
        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
        </svg>
      </button>

      <div class="flex items-center gap-2">
        <button
          @click="$emit('decrement')"
          class="w-8 h-8 flex items-center justify-center rounded-full border border-gray-300 hover:bg-gray-100 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          :disabled="isUpdating"
        >
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 12H4" />
          </svg>
        </button>
        
        <span class="w-12 text-center font-semibold text-lg">
          {{ item.quantity }}
        </span>
        
        <button
          @click="$emit('increment')"
          class="w-8 h-8 flex items-center justify-center rounded-full border border-gray-300 hover:bg-gray-100 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          :disabled="isUpdating"
        >
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
          </svg>
        </button>
      </div>

      <div class="text-right">
        <div class="text-sm text-gray-500">Subtotal</div>
        <div class="text-xl font-bold text-gray-900">
          ${{ item.subtotal.toFixed(2) }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  item: {
    type: Object,
    required: true
  },
  isUpdating: {
    type: Boolean,
    default: false
  },
  isRemoving: {
    type: Boolean,
    default: false
  }
})

defineEmits(['increment', 'decrement', 'remove'])
</script>
