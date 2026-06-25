<template>
  <v-app>
    <!-- Навигация -->
    <v-app-bar v-if="isAuthenticated" color="primary" dark elevation="2" app fixed height="64">
      <v-container class="px-2 px-sm-4 container-limited">
        <v-row align="center" justify="space-between" no-gutters>
          <!-- Логотип -->
          <v-col cols="auto">
            <v-app-bar-title
              @click="$router.push('/')"
              style="cursor: pointer; font-weight: bold; font-size: 1.1rem"
              class="text-truncate"
            >
              🏋️ Fitness Tracker
            </v-app-bar-title>
          </v-col>

          <!-- Навигация -->
          <v-col cols="auto">
            <!-- Десктопная навигация -->
            <div class="d-none d-sm-flex align-center">
              <v-btn
                v-for="item in menuItems"
                :key="item.path"
                :to="item.path"
                variant="text"
                class="text-white"
                size="default"
                density="compact"
              >
                {{ item.title }}
              </v-btn>
              <v-btn
                color="white"
                variant="outlined"
                @click="logout"
                class="ml-2"
                size="default"
                density="compact"
              >
                Выйти
              </v-btn>
            </div>

            <!-- Мобильное меню -->
            <div class="d-sm-none">
              <v-menu offset-y>
                <template v-slot:activator="{ props }">
                  <v-btn v-bind="props" icon color="white" variant="text" size="small">
                    <v-icon>mdi-menu</v-icon>
                  </v-btn>
                </template>
                <v-list>
                  <v-list-item v-for="item in menuItems" :key="item.path" :to="item.path">
                    <v-list-item-title>{{ item.title }}</v-list-item-title>
                  </v-list-item>
                  <v-divider />
                  <v-list-item @click="logout">
                    <v-list-item-title class="text-error">Выйти</v-list-item-title>
                  </v-list-item>
                </v-list>
              </v-menu>
            </div>
          </v-col>
        </v-row>
      </v-container>
    </v-app-bar>

    <!-- Основной контент -->
    <v-main>
      <v-container fluid class="pa-2 pa-sm-4" :class="{ 'login-container': isLoginPage }">
        <div class="container-limited">
          <router-view />
        </div>
      </v-container>
    </v-main>

    <!-- Footer -->
    <v-footer v-if="isAuthenticated" app color="grey-lighten-2" class="mt-4" height="auto" inset>
      <v-container class="container-limited">
        <v-row justify="center">
          <v-col cols="12" class="text-center">
            <div class="text-caption text-grey-darken-1">
              Разработал Алисов Никита, группа ПИ-Тb 21
            </div>
          </v-col>
        </v-row>
      </v-container>
    </v-footer>
  </v-app>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useUserStore } from './stores/modules/user'

const router = useRouter()
const route = useRoute()
const userStore = useUserStore()

const isAuthenticated = computed(() => userStore.getIsAuthenticated)
const isLoginPage = computed(() => route.path === '/login')

const menuItems = [
  { title: 'Дашборд', path: '/' },
  { title: 'Тренировки', path: '/workouts' },
  { title: 'Питание', path: '/nutrition' },
  { title: 'Профиль', path: '/profile' },
]

const logout = () => {
  userStore.logout()
  router.push('/login')
}

userStore.loadFromStorage()
</script>

<style>
/* Глобальные стили */
html,
body {
  margin: 0;
  padding: 0;
  height: 100%;
  overflow-x: hidden;
}

/* Стили для контейнера */
.container-limited {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 10px;
}

@media (min-width: 600px) {
  .container-limited {
    padding: 0 20px;
  }
}

@media (min-width: 1600px) {
  .container-limited {
    max-width: 1400px;
  }
}

/* Стили для страницы входа */
.login-container {
  padding: 0 !important;
  margin: 0 !important;
  height: 100vh;
}

/* Мобильные стили */
@media (max-width: 600px) {
  .v-container {
    padding-left: 8px !important;
    padding-right: 8px !important;
  }

  .v-app-bar .v-container {
    padding-left: 8px !important;
    padding-right: 8px !important;
  }

  .v-app-bar-title {
    font-size: 0.9rem !important;
  }

  .v-footer {
    padding: 12px 0 !important;
  }

  .v-footer .text-caption {
    font-size: 0.7rem !important;
  }
}

/* Стили для карточек */
.v-card {
  transition:
    transform 0.2s ease,
    box-shadow 0.2s ease;
}

.v-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1) !important;
}

.text-truncate {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

/* Анимации */
@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.fade-in {
  animation: fadeIn 0.3s;
}

.v-footer {
  border-top: 1px solid rgba(0, 0, 0, 0.05);
}

/* Отступ для контента от хедера */
.v-main {
  padding-top: 64px !important;
}

/* На мобильных устройствах хедер меньше */
@media (max-width: 600px) {
  .v-main {
    padding-top: 56px !important;
  }
}

/* Для страницы входа убираем отступ */
.login-container.v-container {
  padding-top: 0 !important;
}

/* Стили для страницы входа - полный экран */
.v-application--wrap {
  min-height: 100vh;
}
</style>
