<template>
  <v-card class="mx-auto" max-width="500">
    <v-card-title class="text-h5 text-center bg-primary text-white py-4">
      <v-icon left large>mdi-account-plus</v-icon>
      Create an Account
    </v-card-title>

    <v-card-text class="pt-6">
      <v-form ref="formRef" @submit.prevent="handleRegister">
        <v-row>
          <v-col cols="12" sm="6">
            <v-text-field
              v-model="firstName"
              label="First Name"
              prepend-inner-icon="mdi-account"
              :rules="nameRules"
              variant="outlined"
              required
            ></v-text-field>
          </v-col>
          <v-col cols="12" sm="6">
            <v-text-field
              v-model="lastName"
              label="Last Name"
              prepend-inner-icon="mdi-account"
              :rules="nameRules"
              variant="outlined"
              required
            ></v-text-field>
          </v-col>
        </v-row>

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

        <v-text-field
          v-model="confirmPassword"
          label="Confirm Password"
          :type="showConfirmPassword ? 'text' : 'password'"
          prepend-inner-icon="mdi-lock-check"
          :append-inner-icon="showConfirmPassword ? 'mdi-eye' : 'mdi-eye-off'"
          @click:append-inner="showConfirmPassword = !showConfirmPassword"
          :rules="confirmPasswordRules"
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
          :loading="registerMutation.isPending.value"
          :disabled="registerMutation.isPending.value"
        >
          Register
        </v-btn>
      </v-form>
    </v-card-text>

    <v-card-actions class="justify-center pb-4">
      <div class="text-body-2">
        Already have an account?
        <router-link to="/login" class="text-primary font-weight-bold text-decoration-none">
          Login here
        </router-link>
      </div>
    </v-card-actions>
  </v-card>
</template>

<script setup>
import { ref } from 'vue'
import { useAuth } from '../../composables/useAuth'

const { registerMutation } = useAuth()

const formRef = ref(null)
const firstName = ref('')
const lastName = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const showPassword = ref(false)
const showConfirmPassword = ref(false)
const errorMessage = ref('')

const nameRules = [
  v => !!v || 'This field is required',
  v => v.length >= 2 || 'Must be at least 2 characters'
]

const emailRules = [
  v => !!v || 'Email is required',
  v => /.+@.+\..+/.test(v) || 'Email must be valid'
]

const passwordRules = [
  v => !!v || 'Password is required',
  v => v.length >= 6 || 'Password must be at least 6 characters'
]

const confirmPasswordRules = [
  v => !!v || 'Please confirm your password',
  v => v === password.value || 'Passwords do not match'
]

const handleRegister = async () => {
  const { valid } = await formRef.value.validate()
  
  if (valid) {
    errorMessage.value = ''
    try {
      await registerMutation.mutateAsync({
        firstName: firstName.value,
        lastName: lastName.value,
        email: email.value,
        password: password.value
      })
    } catch (error) {
      errorMessage.value = error.response?.data?.message || 'Registration failed. Please try again.'
    }
  }
}
</script>

<style scoped>
/* Add any register-specific styles here */
</style>
