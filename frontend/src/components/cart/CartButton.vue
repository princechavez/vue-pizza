<template>
  <router-link
    to="/cart"
    class="relative inline-flex items-center justify-center p-2 rounded-full bg-primary-600 text-white hover:bg-primary-700 transition-colors shadow-md hover:shadow-lg"
    :class="{ 'animate-pulse': isAddingToCart }"
  >
    <svg
      class="w-6 h-6"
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
    
    <!-- Item count badge -->
    <span
      v-if="totalItems > 0"
      class="absolute -top-1 -right-1 bg-red-600 text-white text-xs font-bold rounded-full h-5 w-5 flex items-center justify-center"
    >
      {{ totalItems > 99 ? '99+' : totalItems }}
    </span>
  </router-link>
</template>

<script setup>
import { useCart } from '../../composables/useCart'

const { totalItems, isAddingToCart } = useCart()
</script>
