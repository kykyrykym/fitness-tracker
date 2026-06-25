<template>
  <div>
    <h1 class="text-h4 font-weight-bold mb-6">👤 Мой профиль</h1>

    <v-row>
      <v-col cols="12" md="8">
        <v-card elevation="2" class="pa-6">
          <div class="d-flex align-center ga-4 mb-6">
            <v-avatar size="80" color="primary" class="text-h3 text-white">
              {{ userInitials }}
            </v-avatar>
            <div>
              <div class="text-h5 font-weight-bold">{{ user.name || 'Пользователь' }}</div>
              <div class="text-subtitle-1 text-grey">{{ user.email || 'email@example.com' }}</div>
            </div>
          </div>

          <v-row>
            <v-col cols="4">
              <div class="text-caption text-grey">Вес</div>
              <div class="text-h6">{{ user.weight || 75 }} кг</div>
            </v-col>
            <v-col cols="4">
              <div class="text-caption text-grey">Рост</div>
              <div class="text-h6">{{ user.height || 180 }} см</div>
            </v-col>
            <v-col cols="4">
              <div class="text-caption text-grey">Цель</div>
              <div class="text-h6">{{ user.goal || 'Набор массы' }}</div>
            </v-col>
          </v-row>

          <v-divider class="my-4" />

          <div class="d-flex ga-4 flex-wrap">
            <v-btn color="primary" prepend-icon="mdi-pencil" @click="showEditForm = true">
              Редактировать профиль
            </v-btn>
            <v-btn color="error" prepend-icon="mdi-logout" @click="handleLogout"> Выйти </v-btn>
          </div>
        </v-card>
      </v-col>
    </v-row>

    <!-- Форма редактирования -->
    <v-dialog v-model="showEditForm" max-width="500">
      <v-card>
        <v-card-title class="text-h5">Редактировать профиль</v-card-title>
        <v-card-text>
          <v-form @submit.prevent="updateProfile">
            <v-text-field v-model="editUser.name" label="Имя" variant="outlined" />

            <v-row>
              <v-col cols="6">
                <v-text-field
                  v-model.number="editUser.weight"
                  label="Вес (кг)"
                  type="number"
                  step="0.5"
                  variant="outlined"
                />
              </v-col>
              <v-col cols="6">
                <v-text-field
                  v-model.number="editUser.height"
                  label="Рост (см)"
                  type="number"
                  variant="outlined"
                />
              </v-col>
            </v-row>

            <v-select v-model="editUser.goal" label="Цель" :items="goals" variant="outlined" />

            <v-card-actions>
              <v-btn type="submit" color="success">Сохранить</v-btn>
              <v-btn @click="showEditForm = false">Отмена</v-btn>
            </v-card-actions>
          </v-form>
        </v-card-text>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../stores/modules/user'

const router = useRouter()
const userStore = useUserStore()

const user = computed(() => userStore.user || {})
const showEditForm = ref(false)

const goals = ['Похудение', 'Поддержание веса', 'Набор массы']

const userInitials = computed(() => {
  const name = user.value.name || 'Пользователь'
  return name
    .split(' ')
    .map((n) => n[0])
    .join('')
    .toUpperCase()
    .slice(0, 2)
})

const editUser = ref({
  name: user.value.name || '',
  weight: user.value.weight || 75,
  height: user.value.height || 180,
  goal: user.value.goal || 'Набор массы',
})

const updateProfile = () => {
  userStore.setUser({
    ...user.value,
    ...editUser.value,
  })
  showEditForm.value = false
  // Показываем уведомление
}

const handleLogout = () => {
  if (confirm('Вы уверены, что хотите выйти?')) {
    userStore.logout()
    router.push('/login')
  }
}
</script>
