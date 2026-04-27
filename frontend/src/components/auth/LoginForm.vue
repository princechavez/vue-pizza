<template>
  <v-card class="mx-auto" max-width="500">
    <v-card-title class="text-h5 text-center bg-primary text-white py-4">
      <v-icon left large>mdi-login</v-icon>
      Login to My Pizza App
    </v-card-title>

    <v-card-text class="pt-6">
      <v-form ref="formRef" @submit.prevent="handleLogin">
        <v-text-field
          v-model="email"
          label="Email"
          type="email"
          prepend-inner-icon="mdi-email"
          :rules="emailRules"
          variant="outlined"
          required
        ></v-text-field>

        <v-text-field
          v-model="password"
          label="Password"
          :type="showPassword ? 'text' : 'password'"
          prepend-inner-icon="mdi-lock"
          :append-inner-icon="showPassword ? 'mdi-eye' : 'mdi-eye-off'"
          @click:append-inner="showPassword = !showPassword"
          :rules="passwordRules"
          variant="outlined"
          required
        ></v-text-field>

        <v-alert v-if="errorMessage" type="error" class="mb-4" closable @click:close="errorMessage = ''">
          {{ errorMessage }}
        </v-alert>

        <v-btn
          type="submit"
          color="primary"
          block
          size="large"
          :loading="loginMutation.isPending.value"
          :disabled="loginMutation.isPending.value"
        >
          Login
        </v-btn>
      </v-form>
    </v-card-text>

    <v-card-actions class="justify-center pb-4">
      <div class="text-body-2">
        Don't have an account?
        <router-link to="/register" class="text-primary font-weight-bold text-decoration-none">
          Register here
        </router-link>
      </div>
    </v-card-actions>
  </v-card>
</template>

<script setup>
import { ref } from 'vue'
import { useAuth } from '../../composables/useAuth'

const { loginMutation } = useAuth()

const formRef = ref(null)
const email = ref('')
const password = ref('')
const showPassword = ref(false)
const errorMessage = ref('')

const emailRules = [
  v => !!v || 'Email is required',
  v => /.+@.+\..+/.test(v) || 'Email must be valid'
]

const passwordRules = [
  v => !!v || 'Password is required',
  v => v.length >= 6 || 'Password must be at least 6 characters'
]

const handleLogin = async () => {
  const { valid } = await formRef.value.validate()
  
  if (valid) {
    errorMessage.value = ''
    try {
      await loginMutation.mutateAsync({
        email: email.value,
        password: password.value
      })
    } catch (error) {
      errorMessage.value = error.response?.data?.message || 'Login failed. Please check your credentials.'
    }
  }
}
</script>

<style scoped>
/* Add any login-specific styles here */
</style>
