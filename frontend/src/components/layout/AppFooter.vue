<template>
  <v-footer app color="grey-darken-3" dark class="text-center">
    <v-container>
      <v-row justify="center">
        <v-col cols="12">
          <div class="text-body-2">
            <v-icon small class="mr-1">mdi-pizza</v-icon>
            My Pizza App © {{ currentYear }}
          </div>
          <div class="text-caption mt-2">
            Built with Vue 3, Vuetify, and ASP.NET Core 9
          </div>
        </v-col>
      </v-row>
    </v-container>
  </v-footer>
</template>

<script setup>
import { computed } from 'vue'

const currentYear = computed(() => new Date().getFullYear())
</script>

<style scoped>
/* Add any footer-specific styles here */
</style>
