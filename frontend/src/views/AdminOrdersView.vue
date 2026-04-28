<template>
  <div class="flex min-h-screen bg-gray-50">
    <!-- Sidebar -->
    <AdminSidebar />

    <!-- Main Content -->
    <div class="flex-1 overflow-x-hidden">
      <div class="p-8">
        <!-- Header -->
        <div class="mb-8">
          <h1 class="text-3xl font-bold text-gray-900">Order Management</h1>
          <p class="text-gray-600 mt-2">View and manage all customer orders</p>
        </div>

        <!-- Statistics -->
        <div class="mb-8">
          <div v-if="isLoadingStats" class="text-center py-8">
            <div class="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-primary-600"></div>
          </div>
          <OrderStatistics v-else :statistics="statistics" />
        </div>

        <!-- Orders Table -->
        <OrdersTable
          :orders="orders"
          @filter-change="handleFilterChange"
          @refresh="refetch"
          @row-click="handleRowClick"
          @view-details="handleViewDetails"
        />
      </div>
    </div>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { useAdminOrders } from '../composables/useAdminOrders'
import AdminSidebar from '../components/admin/AdminSidebar.vue'
import OrderStatistics from '../components/admin/OrderStatistics.vue'
import OrdersTable from '../components/admin/OrdersTable.vue'

const router = useRouter()

const {
  orders,
  statistics,
  isLoading,
  isLoadingStats,
  setStatusFilter,
  refetch,
  refetchStats
} = useAdminOrders()

const handleFilterChange = (status) => {
  setStatusFilter(status)
}

const handleRowClick = (order) => {
  router.push(`/admin/orders/${order.id}`)
}

const handleViewDetails = (order) => {
  router.push(`/admin/orders/${order.id}`)
}
</script>
