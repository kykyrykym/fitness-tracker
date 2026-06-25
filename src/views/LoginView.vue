@"
<template>
  <v-container fluid class="login-page pa-0 ma-0 fill-height">
    <v-row justify="center" align="center" class="fill-height ma-0">
      <v-col cols="12" sm="8" md="5" lg="4">
        <v-card class="pa-4 pa-sm-6" elevation="8" rounded="lg">
          <v-card-title class="text-center text-h4 font-weight-bold primary--text">
            🏋️ Fitness Tracker
          </v-card-title>

          <v-card-subtitle class="text-center text-subtitle-1 mt-2 text-grey">
            Вход в систему
          </v-card-subtitle>

          <v-form @submit.prevent="handleLogin" class="mt-4">
            <v-text-field
              v-model="email"
              label="Email"
              type="email"
              placeholder="Введите email"
              required
              variant="outlined"
              prepend-inner-icon="mdi-email"
              density="comfortable"
            />

            <v-text-field
              v-model="password"
              label="Пароль"
              type="password"
              placeholder="Введите пароль"
              required
              variant="outlined"
              prepend-inner-icon="mdi-lock"
              density="comfortable"
            />

            <v-btn type="submit" color="primary" block size="large" :loading="loading" class="mt-4">
              Войти
            </v-btn>
          </v-form>

          <v-alert v-if="error" type="error" variant="tonal" class="mt-4" density="compact">
            {{ error }}
          </v-alert>

          <v-card-text class="text-center text-caption mt-4 text-grey">
            Нет аккаунта? <a href="#" @click.prevent="showRegister = true">Зарегистрироваться</a>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <!-- Диалог регистрации -->
    <v-dialog v-model="showRegister" max-width="500">
      <v-card>
        <v-card-title class="text-h5">Регистрация</v-card-title>
        <v-card-text>
          <v-form @submit.prevent="handleRegister">
            <v-text-field
              v-model="registerData.email"
              label="Email"
              type="email"
              required
              variant="outlined"
            />
            <v-text-field
              v-model="registerData.password"
              label="Пароль"
              type="password"
              required
              variant="outlined"
            />
            <v-text-field v-model="registerData.firstName" label="Имя" variant="outlined" />
            <v-text-field v-model="registerData.lastName" label="Фамилия" variant="outlined" />
            <v-text-field
              v-model.number="registerData.weight"
              label="Вес (кг)"
              type="number"
              variant="outlined"
            />
            <v-text-field
              v-model.number="registerData.height"
              label="Рост (см)"
              type="number"
              variant="outlined"
            />
            <v-select
              v-model="registerData.goal"
              label="Цель"
              :items="['Похудение', 'Поддержание веса', 'Набор массы']"
              variant="outlined"
            />
            <v-card-actions>
              <v-btn type="submit" color="success" :loading="registerLoading"
                >Зарегистрироваться</v-btn
              >
              <v-btn @click="showRegister = false">Отмена</v-btn>
            </v-card-actions>
          </v-form>
        </v-card-text>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../stores/modules/user'
import { authApi } from '../api/auth'

const router = useRouter()
const userStore = useUserStore()

const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')
const showRegister = ref(false)
const registerLoading = ref(false)

const registerData = ref({
  email: '',
  password: '',
  firstName: '',
  lastName: '',
  weight: 75,
  height: 180,
  goal: 'Набор массы',
})

const handleLogin = async () => {
  loading.value = true
  error.value = ''

  try {
    const response = await authApi.login({
      email: email.value,
      password: password.value,
    })

    const user = response.data
    userStore.setUser({
      email: user.email,
      name: user.firstName,
      weight: user.weight,
      height: user.height,
      goal: user.goal,
    })
    userStore.setToken(user.token)
    router.push('/')
  } catch (err) {
    error.value = err.response?.data || 'Ошибка входа'
  } finally {
    loading.value = false
  }
}

const handleRegister = async () => {
  registerLoading.value = true
  try {
    await authApi.register(registerData.value)
    showRegister.value = false
    email.value = registerData.value.email
    password.value = registerData.value.password
    await handleLogin()
  } catch (err) {
    error.value = err.response?.data || 'Ошибка регистрации'
  } finally {
    registerLoading.value = false
  }
}
</script>

<style scoped>
.login-page {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  min-height: 100vh;
  height: 100vh;
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  position: fixed;
  top: 0;
  left: 0;
  z-index: 999;
  margin: 0;
  padding: 0;
}

@media (max-width: 600px) {
  .login-page {
    padding: 16px;
    min-height: 100vh;
    height: 100vh;
  }
}
</style>
"@ | Out-File -FilePath src\views\LoginView.vue -Encoding utf8
