<template>
  <v-container class="fill-height" fluid>
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="6" lg="4">
        <div class="text-center mb-6">
          <v-icon color="primary" size="80">mdi-pizza</v-icon>
          <h2 class="text-h4 font-weight-bold mt-2">My Pizza App</h2>
        </div>
        <LoginForm />
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import LoginForm from '../components/auth/LoginForm.vue'
</script>

<style scoped>
.fill-height {
  min-height: calc(100vh - 64px - 64px); /* Subtract header and footer heights */
}
</style>
