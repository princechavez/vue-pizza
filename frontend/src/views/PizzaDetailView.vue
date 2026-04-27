<template>
  <v-container class="py-8">
    <!-- Loading State -->
    <v-row v-if="isLoading" justify="center">
      <v-col cols="12" class="text-center">
        <v-progress-circular
          indeterminate
          color="primary"
          size="64"
        ></v-progress-circular>
        <p class="mt-4 text-h6">Loading pizza details...</p>
      </v-col>
    </v-row>

    <!-- Error State -->
    <v-row v-else-if="error" justify="center">
      <v-col cols="12" md="8">
        <v-alert
          type="error"
          variant="tonal"
          prominent
          border="start"
        >
          <v-alert-title>Error Loading Pizza Details</v-alert-title>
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
        <div class="mt-4">
          <v-btn
            variant="text"
            @click="router.push('/')"
          >
            <v-icon left>mdi-arrow-left</v-icon>
            Back to Pizzas
          </v-btn>
        </div>
      </v-col>
    </v-row>

    <!-- Pizza Details -->
    <PizzaDetails v-else-if="pizza" :pizza="pizza" />

    <!-- Not Found State -->
    <v-row v-else justify="center">
      <v-col cols="12" md="6" class="text-center">
        <v-icon size="100" color="grey">mdi-pizza-outline</v-icon>
        <p class="text-h6 mt-4">Pizza not found</p>
        <v-btn
          class="mt-4"
          color="primary"
          @click="router.push('/')"
        >
          <v-icon left>mdi-arrow-left</v-icon>
          Back to Pizzas
        </v-btn>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { usePizzaDetail } from '../composables/usePizzaDetail'
import PizzaDetails from '../components/pizza/PizzaDetails.vue'

const route = useRoute()
const router = useRouter()

const pizzaId = computed(() => route.params.id)
const { data: pizza, isLoading, error, refetch } = usePizzaDetail(pizzaId)
</script>

<style scoped>
/* Add any detail-specific styles here */
</style>
