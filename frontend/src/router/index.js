import { createRouter, createWebHistory } from 'vue-router'
import { authService } from '../services/authService'

// Import views
import HomeView from '../views/HomeView.vue'
import PizzaDetailView from '../views/PizzaDetailView.vue'
import LoginView from '../views/LoginView.vue'
import RegisterView from '../views/RegisterView.vue'
import CartView from '../views/CartView.vue'
import OrderHistoryView from '../views/OrderHistoryView.vue'
import OrderDetailView from '../views/OrderDetailView.vue'
import AdminDashboardView from '../views/AdminDashboardView.vue'
import AdminOrdersView from '../views/AdminOrdersView.vue'
import AdminOrderDetailView from '../views/AdminOrderDetailView.vue'

const routes = [
  // Public routes
  {
    path: '/',
    name: 'Home',
    component: HomeView,
    meta: { requiresAuth: false }
  },
  {
    path: '/pizza/:id',
    name: 'PizzaDetail',
    component: PizzaDetailView,
    meta: { requiresAuth: false }
  },
  {
    path: '/login',
    name: 'Login',
    component: LoginView,
    meta: { requiresAuth: false, guestOnly: true }
  },
  {
    path: '/register',
    name: 'Register',
    component: RegisterView,
    meta: { requiresAuth: false, guestOnly: true }
  },

  // Customer routes (require authentication)
  {
    path: '/cart',
    name: 'Cart',
    component: CartView,
    meta: { requiresAuth: true }
  },
  {
    path: '/orders',
    name: 'OrderHistory',
    component: OrderHistoryView,
    meta: { requiresAuth: true }
  },
  {
    path: '/orders/:id',
    name: 'OrderDetail',
    component: OrderDetailView,
    meta: { requiresAuth: true }
  },

  // Admin routes (require authentication + staff role)
  {
    path: '/admin',
    name: 'AdminDashboard',
    component: AdminDashboardView,
    meta: { 
      requiresAuth: true, 
      requiresRole: ['Admin', 'Cashier', 'Kitchen']
    }
  },
  {
    path: '/admin/orders',
    name: 'AdminOrders',
    component: AdminOrdersView,
    meta: { 
      requiresAuth: true, 
      requiresRole: ['Admin', 'Cashier', 'Kitchen']
    }
  },
  {
    path: '/admin/orders/:id',
    name: 'AdminOrderDetail',
    component: AdminOrderDetailView,
    meta: { 
      requiresAuth: true, 
      requiresRole: ['Admin', 'Cashier', 'Kitchen']
    }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior(to, from, savedPosition) {
    if (savedPosition) {
      return savedPosition
    } else {
      return { top: 0 }
    }
  }
})

// Navigation guard for authentication and role-based access
router.beforeEach((to, from, next) => {
  const isAuthenticated = authService.isAuthenticated()
  const user = authService.getCurrentUser()
  
  // Redirect to login if route requires auth and user is not authenticated
  if (to.meta.requiresAuth && !isAuthenticated) {
    next({ name: 'Login', query: { redirect: to.fullPath } })
    return
  }
  
  // Redirect to home if route is for guests only and user is authenticated
  if (to.meta.guestOnly && isAuthenticated) {
    next({ name: 'Home' })
    return
  }
  
  // Check role-based access
  if (to.meta.requiresRole) {
    if (!user || !to.meta.requiresRole.includes(user.role)) {
      // User doesn't have required role, redirect to home
      next({ name: 'Home' })
      return
    }
  }
  
  // Otherwise, proceed normally
  next()
})

export default router
