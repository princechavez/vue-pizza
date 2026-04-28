<template>
  <div class="flex min-h-screen bg-gray-50">
    <!-- Sidebar -->
    <AdminSidebar />

    <!-- Main Content -->
    <div class="flex-1 overflow-x-hidden">
      <div class="p-8">
        <!-- Header -->
        <div class="mb-8">
          <h1 class="text-3xl font-bold text-gray-900">Dashboard</h1>
          <p class="text-gray-600 mt-2">Monitor and manage your pizza orders</p>
        </div>

        <!-- Statistics -->
        <div class="mb-8">
          <div v-if="isLoadingStats" class="text-center py-12">
            <div class="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
          </div>
          <OrderStatistics v-else :statistics="statistics" />
        </div>

        <!-- Recent Orders -->
        <div class="bg-white rounded-lg shadow-md p-6">
          <div class="flex justify-between items-center mb-6">
            <h2 class="text-xl font-bold text-gray-900">Recent Orders</h2>
            <router-link
              to="/admin/orders"
              class="text-primary-600 hover:text-primary-700 font-semibold text-sm"
            >
              View All →
            </router-link>
          </div>

          <div v-if="isLoading" class="text-center py-8">
            <div class="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-primary-600"></div>
          </div>

          <div v-else-if="recentOrders.length === 0" class="text-center py-8 text-gray-500">
            No recent orders
          </div>

          <div v-else class="overflow-x-auto">
            <table class="min-w-full divide-y divide-gray-200">
              <thead>
                <tr>
                  <th class="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Order ID</th>
                  <th class="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Customer</th>
                  <th class="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Total</th>
                  <th class="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
                  <th class="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">Time</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-gray-200">
                <tr
                  v-for="order in recentOrders"
                  :key="order.id"
                  class="hover:bg-gray-50 cursor-pointer"
                  @click="router.push(`/admin/orders/${order.id}`)"
                >
                  <td class="px-4 py-3 text-sm font-medium text-gray-900">
                    #{{ order.id.substring(0, 8).toUpperCase() }}
                  </td>
                  <td class="px-4 py-3 text-sm text-gray-900">{{ order.userName }}</td>
                  <td class="px-4 py-3 text-sm font-semibold text-gray-900">${{ order.totalPrice.toFixed(2) }}</td>
                  <td class="px-4 py-3">
                    <OrderStatusBadge :status="order.status" />
                  </td>
                  <td class="px-4 py-3 text-sm text-gray-500">{{ formatTime(order.createdAt) }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAdminOrders } from '../composables/useAdminOrders'
import AdminSidebar from '../components/admin/AdminSidebar.vue'
import OrderStatistics from '../components/admin/OrderStatistics.vue'
import OrderStatusBadge from '../components/order/OrderStatusBadge.vue'

const router = useRouter()

const { orders, statistics, isLoading, isLoadingStats } = useAdminOrders()

const recentOrders = computed(() => {
  return orders.value.slice(0, 10)
})

const formatTime = (dateString) => {
  const date = new Date(dateString)
  const now = new Date()
  const diff = now - date
  const minutes = Math.floor(diff / 60000)
  const hours = Math.floor(minutes / 60)
  
  if (minutes < 60) {
    return `${minutes} min ago`
  } else if (hours < 24) {
    return `${hours} hours ago`
  } else {
    return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
  }
}
</script>
