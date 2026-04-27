<template>
  <v-card
    class="pizza-card h-100"
    hover
    @click="goToDetail"
  >
    <v-img
      :src="pizzaImage"
      height="200"
      cover
      class="text-white"
    >
      <v-card-title class="pizza-title">{{ pizza.name }}</v-card-title>
    </v-img>

    <v-card-text class="pt-4">
      <p class="text-body-2 mb-3">{{ pizza.description }}</p>
      
      <div class="d-flex justify-space-between align-center">
        <div>
          <div class="text-caption text-grey">Base Price</div>
          <div class="text-body-2">${{ pizza.basePrice.toFixed(2) }}</div>
        </div>
        <div class="text-right">
          <div class="text-caption text-grey">Total Price</div>
          <div class="text-h6 text-primary font-weight-bold">
            ${{ pizza.computedPrice.toFixed(2) }}
          </div>
        </div>
      </div>
    </v-card-text>

    <v-card-actions>
      <v-btn
        color="primary"
        variant="text"
        block
        @click.stop="goToDetail"
      >
        <v-icon left>mdi-information</v-icon>
        View Details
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
  'Margherita': 'https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=400&h=300&fit=crop',
  'Pepperoni': 'https://images.unsplash.com/photo-1628840042765-356cda07504e?w=400&h=300&fit=crop',
  'Hawaiian': 'https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=400&h=300&fit=crop',
  'Meat Lovers': 'https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?w=400&h=300&fit=crop',
  'Veggie Supreme': 'https://images.unsplash.com/photo-1571997478779-2adcbbe9ab2f?w=400&h=300&fit=crop'
}

const pizzaImage = computed(() => {
  return pizzaImages[props.pizza.name] || 'https://images.unsplash.com/photo-1513104890138-7c749659a591?w=400&h=300&fit=crop'
})

const goToDetail = () => {
  router.push({ name: 'PizzaDetail', params: { id: props.pizza.id } })
}
</script>

<style scoped>
.pizza-card {
  cursor: pointer;
  transition: transform 0.2s ease-in-out;
  display: flex;
  flex-direction: column;
}

.pizza-card:hover {
  transform: translateY(-4px);
}

.pizza-title {
  background: linear-gradient(to bottom, rgba(0,0,0,0.7), rgba(0,0,0,0.3));
  text-shadow: 2px 2px 4px rgba(0,0,0,0.8);
}

.h-100 {
  height: 100%;
}
</style>
