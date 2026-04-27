<template>
  <v-container class="py-8">
    <!-- Hero Section -->
    <v-row class="mb-8">
      <v-col cols="12" class="text-center">
        <h1 class="text-h3 font-weight-bold mb-4">
          <v-icon color="primary" size="x-large" class="mr-2">mdi-pizza</v-icon>
          Welcome to My Pizza App
        </h1>
        <p class="text-h6 text-grey-darken-1">
          Discover our delicious handcrafted pizzas
        </p>
      </v-col>
    </v-row>

    <!-- Loading State -->
    <v-row v-if="isLoading" justify="center">
      <v-col cols="12" class="text-center">
        <v-progress-circular
          indeterminate
          color="primary"
          size="64"
        ></v-progress-circular>
        <p class="mt-4 text-h6">Loading pizzas...</p>
      </v-col>
    </v-row>

    <!-- Error State -->
    <v-row v-else-if="error" justify="center">
      <v-col cols="12" md="6">
        <v-alert
          type="error"
          variant="tonal"
          prominent
          border="start"
        >
          <v-alert-title>Error Loading Pizzas</v-alert-title>
          <div>{{ error.message }}</div>
          <template v-slot:append>
            <v-btn
              color="error"
              variant="text"
              @click="refetch"
            >
              Retry
            </v-btn>
          </template>
        </v-alert>
      </v-col>
    </v-row>

    <!-- Pizza Grid -->
    <v-row v-else-if="pizzas && pizzas.length > 0">
      <v-col
        v-for="pizza in pizzas"
        :key="pizza.id"
        cols="12"
        sm="6"
        md="4"
        lg="3"
      >
        <PizzaCard :pizza="pizza" />
      </v-col>
    </v-row>

    <!-- Empty State -->
    <v-row v-else justify="center">
      <v-col cols="12" md="6" class="text-center">
        <v-icon size="100" color="grey">mdi-pizza-outline</v-icon>
        <p class="text-h6 mt-4">No pizzas available</p>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { usePizzas } from '../composables/usePizzas'
import PizzaCard from '../components/pizza/PizzaCard.vue'

const { data: pizzas, isLoading, error, refetch } = usePizzas()
</script>

<style scoped>
/* Add any home-specific styles here */
</style>
