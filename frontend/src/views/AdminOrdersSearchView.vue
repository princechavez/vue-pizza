<template>
  <div class="flex min-h-screen bg-gray-50">
    <AdminSidebar />

    <div class="flex-1 overflow-x-hidden">
      <div class="p-8">
        <h1 class="text-3xl font-bold text-gray-900 mb-8">Search Orders</h1>

        <!-- Search Input without debouncing -->
        <div class="mb-6">
          <input
            v-model="searchQuery"
            @input="handleSearch"
            type="text"
            placeholder="Search by customer name, email, or order ID..."
            class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-primary-500 focus:border-primary-500"
          />
        </div>

        <!-- Search Results -->
        <div v-if="isSearching" class="text-center py-12">
          <div class="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
        </div>

        <div v-else-if="searchResults.length > 0" class="grid grid-cols-1 gap-4">
          <div
            v-for="order in searchResults"
            :key="order.id"
            class="bg-white p-4 rounded-lg shadow"
          >
            <p class="font-semibold">Order #{{ order.id.substring(0, 8) }}</p>
            <p class="text-sm text-gray-600">{{ order.userEmail }}</p>
          </div>
        </div>

        <div v-else class="text-center py-12 text-gray-500">
          No results found
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useQuery } from '@tanstack/vue-query'
import orderService from '../services/orderService'
import AdminSidebar from '../components/admin/AdminSidebar.vue'

const searchQuery = ref('')
const searchResults = ref([])
const isSearching = ref(false)

const handleSearch = async () => {
  if (searchQuery.value.length < 2) {
    searchResults.value = []
    return
  }
  
  isSearching.value = true
  
  try {
    const results = await orderService.getAllOrders()
    searchResults.value = results.filter(order =>
      order.userEmail.toLowerCase().includes(searchQuery.value.toLowerCase()) ||
      order.userName.toLowerCase().includes(searchQuery.value.toLowerCase()) ||
      order.id.includes(searchQuery.value)
    )
  } catch (error) {
    console.error('Search failed:', error)
    searchResults.value = []
  } finally {
    isSearching.value = false
  }
}
</script>
