<template>
  <div class="bg-gray-800 text-white h-screen w-64 flex flex-col">
    <!-- Logo/Title -->
    <div class="p-6 border-b border-gray-700">
      <h1 class="text-2xl font-bold">Pizza Admin</h1>
      <p class="text-gray-400 text-sm mt-1">Management Dashboard</p>
    </div>

    <!-- Navigation -->
    <nav class="flex-1 overflow-y-auto p-4">
      <ul class="space-y-2">
        <li>
          <router-link
            to="/admin"
            class="flex items-center gap-3 px-4 py-3 rounded-lg hover:bg-gray-700 transition-colors"
            :class="{ 'bg-gray-700': $route.path === '/admin' }"
          >
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
            </svg>
            Dashboard
          </router-link>
        </li>
        
        <li>
          <router-link
            to="/admin/orders"
            class="flex items-center gap-3 px-4 py-3 rounded-lg hover:bg-gray-700 transition-colors"
            :class="{ 'bg-gray-700': $route.path.startsWith('/admin/orders') }"
          >
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
            </svg>
            Orders
          </router-link>
        </li>

        <li>
          <router-link
            to="/"
            class="flex items-center gap-3 px-4 py-3 rounded-lg hover:bg-gray-700 transition-colors"
          >
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 3h2l.4 2M7 13h10l4-8H5.4M7 13L5.4 5M7 13l-2.293 2.293c-.63.63-.184 1.707.707 1.707H17m0 0a2 2 0 100 4 2 2 0 000-4zm-8 2a2 2 0 11-4 0 2 2 0 014 0z" />
            </svg>
            Back to Store
          </router-link>
        </li>
      </ul>
    </nav>

    <!-- User Info -->
    <div class="p-4 border-t border-gray-700">
      <div class="flex items-center gap-3">
        <div class="w-10 h-10 rounded-full bg-primary-600 flex items-center justify-center">
          <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd" d="M10 9a3 3 0 100-6 3 3 0 000 6zm-7 9a7 7 0 1114 0H3z" clip-rule="evenodd" />
          </svg>
        </div>
        <div class="flex-1 min-w-0">
          <p class="text-sm font-medium truncate">{{ userEmail }}</p>
          <p class="text-xs text-gray-400">{{ userRole }}</p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useAuth } from '../../composables/useAuth'

const { user } = useAuth()

const userEmail = computed(() => user.value?.email || 'Admin')
const userRole = computed(() => user.value?.role || 'Staff')
</script>
