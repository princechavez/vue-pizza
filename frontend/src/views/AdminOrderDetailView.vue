<template>
  <div class="flex min-h-screen bg-gray-50">
    <!-- Sidebar -->
    <AdminSidebar />

    <!-- Main Content -->
    <div class="flex-1 overflow-x-hidden">
      <div class="p-8">
        <!-- Back Button -->
        <button
          @click="router.push('/admin/orders')"
          class="flex items-center text-gray-600 hover:text-gray-900 mb-6"
        >
          <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
          </svg>
          Back to Orders
        </button>

        <!-- Loading State -->
        <div v-if="isLoading" class="text-center py-12">
          <div class="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
          <p class="mt-4 text-gray-600">Loading order details...</p>
        </div>

        <!-- Error State -->
        <div v-else-if="isError" class="bg-red-50 border border-red-200 rounded-lg p-6 text-center">
          <p class="text-red-800">Failed to load order details. Please try again.</p>
          <button
            @click="refetch"
            class="mt-4 px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700"
          >
            Retry
          </button>
        </div>

        <!-- Order Details -->
        <div v-else-if="order" class="max-w-4xl">
          <!-- Status Update Panel -->
          <div class="bg-white rounded-lg shadow-md p-6 mb-6">
            <h2 class="text-lg font-bold text-gray-900 mb-4">Update Order Status</h2>
            <div class="flex gap-4 items-end">
              <div class="flex-1">
                <OrderStatusSelector
                  v-model="selectedStatus"
                  label="Order Status"
                  :disabled="isUpdatingStatus"
                />
              </div>
              <button
                @click="handleStatusUpdate"
                :disabled="isUpdatingStatus || selectedStatus === order.status"
                class="px-6 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
              >
                {{ isUpdatingStatus ? 'Updating...' : 'Update Status' }}
              </button>
            </div>
          </div>

          <!-- Order Details Component -->
          <OrderDetails
            :order="order"
            :show-customer-info="true"
            :show-timeline="true"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAdminOrder } from '../composables/useAdminOrders'
import AdminSidebar from '../components/admin/AdminSidebar.vue'
import OrderDetails from '../components/order/OrderDetails.vue'
import OrderStatusSelector from '../components/admin/OrderStatusSelector.vue'

const router = useRouter()
const route = useRoute()

const { order, isLoading, isError, isUpdatingStatus, updateOrderStatus, refetch } = useAdminOrder(route.params.id)

const selectedStatus = ref('')

// Sync selected status with order status
watch(
  () => order.value?.status,
  (newStatus) => {
    if (newStatus) {
      selectedStatus.value = newStatus
    }
  },
  { immediate: true }
)

const handleStatusUpdate = async () => {
  if (selectedStatus.value === order.value.status) return
  
  try {
    await updateOrderStatus(selectedStatus.value)
    alert('Order status updated successfully!')
  } catch (error) {
    console.error('Failed to update status:', error)
    alert('Failed to update order status. Please try again.')
    selectedStatus.value = order.value.status
  }
}
</script>
