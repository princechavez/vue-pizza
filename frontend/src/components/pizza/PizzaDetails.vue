<template>
  <v-card class="mx-auto" max-width="900">
    <v-img
      :src="pizzaImage"
      height="400"
      cover
      class="text-white"
    >
      <v-card-title class="pizza-title text-h4">{{ pizza.name }}</v-card-title>
    </v-img>

    <v-card-text class="pt-6">
      <v-row>
        <v-col cols="12" md="8">
          <h3 class="text-h6 mb-3">Description</h3>
          <p class="text-body-1 mb-4">{{ pizza.description }}</p>

          <h3 class="text-h6 mb-3">
            <v-icon left color="primary">mdi-food</v-icon>
            Toppings
          </h3>
          <v-list>
            <v-list-item
              v-for="topping in pizza.toppings"
              :key="topping.id"
              class="px-0"
            >
              <template v-slot:prepend>
                <v-icon color="success">mdi-check-circle</v-icon>
              </template>
              <v-list-item-title>
                {{ topping.name }}
              </v-list-item-title>
              <v-list-item-subtitle>
                {{ topping.description }}
              </v-list-item-subtitle>
              <template v-slot:append>
                <div class="text-caption text-grey">
                  +${{ topping.price.toFixed(2) }}
                </div>
              </template>
            </v-list-item>
          </v-list>
        </v-col>

        <v-col cols="12" md="4">
          <v-card variant="outlined" class="sticky-card">
            <v-card-text>
              <h3 class="text-h6 mb-4">Price Breakdown</h3>
              
              <div class="d-flex justify-space-between mb-2">
                <span class="text-body-2">Base Price:</span>
                <span class="text-body-2 font-weight-bold">
                  ${{ pizza.basePrice.toFixed(2) }}
                </span>
              </div>

              <div class="d-flex justify-space-between mb-2">
                <span class="text-body-2">Toppings:</span>
                <span class="text-body-2 font-weight-bold">
                  ${{ toppingsTotal.toFixed(2) }}
                </span>
              </div>

              <v-divider class="my-3"></v-divider>

              <div class="d-flex justify-space-between mb-4">
                <span class="text-h6">Total:</span>
                <span class="text-h5 text-primary font-weight-bold">
                  ${{ pizza.computedPrice.toFixed(2) }}
                </span>
              </div>

              <v-btn
                color="success"
                block
                size="large"
                disabled
              >
                <v-icon left>mdi-cart-plus</v-icon>
                Add to Cart (Coming Soon)
              </v-btn>
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>
    </v-card-text>

    <v-card-actions class="px-6 pb-4">
      <v-btn
        variant="text"
        @click="router.push('/')"
      >
        <v-icon left>mdi-arrow-left</v-icon>
        Back to Pizzas
      </v-btn>
    </v-card-actions>
  </v-card>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'

const props = defineProps({
  pizza: {
    type: Object,
    required: true
  }
})

const router = useRouter()

// Pizza images from Unsplash
const pizzaImages = {
  'Margherita': 'https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=900&h=400&fit=crop',
  'Pepperoni': 'https://images.unsplash.com/photo-1628840042765-356cda07504e?w=900&h=400&fit=crop',
  'Hawaiian': 'https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=900&h=400&fit=crop',
  'Meat Lovers': 'https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?w=900&h=400&fit=crop',
  'Veggie Supreme': 'https://images.unsplash.com/photo-1571997478779-2adcbbe9ab2f?w=900&h=400&fit=crop'
}

const pizzaImage = computed(() => {
  return pizzaImages[props.pizza.name] || 'https://images.unsplash.com/photo-1513104890138-7c749659a591?w=900&h=400&fit=crop'
})

const toppingsTotal = computed(() => {
  return props.pizza.toppings?.reduce((sum, topping) => sum + topping.price, 0) || 0
})
</script>

<style scoped>
.pizza-title {
  background: linear-gradient(to bottom, rgba(0,0,0,0.7), rgba(0,0,0,0.3));
  text-shadow: 2px 2px 8px rgba(0,0,0,0.9);
}

.sticky-card {
  position: sticky;
  top: 20px;
}

@media (max-width: 960px) {
  .sticky-card {
    position: static;
  }
}
</style>
