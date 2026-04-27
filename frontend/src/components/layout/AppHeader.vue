<template>
  <v-app-bar app color="primary" dark elevation="2">
    <v-app-bar-title class="cursor-pointer" @click="router.push('/')">
      <v-icon class="mr-2">mdi-pizza</v-icon>
      My Pizza App
    </v-app-bar-title>

    <v-spacer></v-spacer>

    <!-- Navigation Menu -->
    <v-btn text @click="router.push('/')">
      <v-icon left>mdi-home</v-icon>
      Home
    </v-btn>

    <!-- Auth Buttons -->
    <template v-if="!isAuthenticated">
      <v-btn text @click="router.push('/login')">
        <v-icon left>mdi-login</v-icon>
        Login
      </v-btn>
      <v-btn text @click="router.push('/register')">
        <v-icon left>mdi-account-plus</v-icon>
        Register
      </v-btn>
    </template>

    <!-- User Menu (when authenticated) -->
    <template v-else>
      <v-menu offset-y>
        <template v-slot:activator="{ props }">
          <v-btn text v-bind="props">
            <v-icon left>mdi-account-circle</v-icon>
            {{ user?.firstName || 'User' }}
            <v-icon right>mdi-chevron-down</v-icon>
          </v-btn>
        </template>
        <v-list>
          <v-list-item @click="logout">
            <v-list-item-title>
              <v-icon left>mdi-logout</v-icon>
              Logout
            </v-list-item-title>
          </v-list-item>
        </v-list>
      </v-menu>
    </template>
  </v-app-bar>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { useAuth } from '../../composables/useAuth'

const router = useRouter()
const { user, isAuthenticated, logout } = useAuth()
</script>

<style scoped>
.cursor-pointer {
  cursor: pointer;
}
</style>
