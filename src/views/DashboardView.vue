<template>
  <div>
    <div class="d-flex justify-space-between align-center mb-4 flex-wrap ga-2">
      <h1 class="text-h5 text-sm-h4 font-weight-bold">📊 Дашборд</h1>
      <div class="d-flex align-center ga-2 flex-wrap">
        <v-btn icon size="small" variant="tonal" @click="changeDate(-1)">
          <v-icon>mdi-chevron-left</v-icon>
        </v-btn>
        <v-text-field
          v-model="selectedDate"
          type="date"
          density="compact"
          style="max-width: 160px"
          hide-details
          @update:model-value="loadData"
        />
        <v-btn icon size="small" variant="tonal" @click="changeDate(1)">
          <v-icon>mdi-chevron-right</v-icon>
        </v-btn>
        <v-btn size="small" color="primary" variant="tonal" @click="resetDate"> Сегодня </v-btn>
      </div>
    </div>

    <v-row v-if="loading" justify="center" class="pa-4 pa-sm-8">
      <v-progress-circular indeterminate color="primary" size="48" />
    </v-row>

    <template v-else>
      <v-row>
        <v-col cols="6" sm="6" md="4">
          <v-card elevation="2" class="pa-2 pa-sm-4 h-100">
            <div class="text-caption text-sm-subtitle-1 text-grey">
              Упражнений за {{ formatDate(selectedDate) }}
              <v-tooltip location="top">
                <template v-slot:activator="{ props }">
                  <v-icon v-bind="props" size="16" color="grey" class="ml-1"
                    >mdi-help-circle</v-icon
                  >
                </template>
                <span>Количество упражнений за выбранную дату</span>
              </v-tooltip>
            </div>
            <div class="text-h6 text-sm-h3 font-weight-bold primary--text mt-1 mt-sm-2">
              {{ todayWorkoutsCount }}
            </div>
          </v-card>
        </v-col>

        <v-col cols="6" sm="6" md="4">
          <v-card elevation="2" class="pa-2 pa-sm-4 h-100">
            <div class="text-caption text-sm-subtitle-1 text-grey">
              Калории за {{ formatDate(selectedDate) }}
              <v-tooltip location="top">
                <template v-slot:activator="{ props }">
                  <v-icon v-bind="props" size="16" color="grey" class="ml-1"
                    >mdi-help-circle</v-icon
                  >
                </template>
                <span>Общее количество калорий за выбранную дату</span>
              </v-tooltip>
            </div>
            <div class="text-h6 text-sm-h3 font-weight-bold success--text mt-1 mt-sm-2">
              {{ totalCalories }} ккал
            </div>
          </v-card>
        </v-col>

        <v-col cols="12" sm="6" md="4">
          <v-card elevation="2" class="pa-2 pa-sm-4 h-100">
            <div class="text-caption text-sm-subtitle-1 text-grey">
              Приемов пищи за {{ formatDate(selectedDate) }}
              <v-tooltip location="top">
                <template v-slot:activator="{ props }">
                  <v-icon v-bind="props" size="16" color="grey" class="ml-1"
                    >mdi-help-circle</v-icon
                  >
                </template>
                <span>Количество приемов пищи за выбранную дату</span>
              </v-tooltip>
            </div>
            <div class="text-h6 text-sm-h3 font-weight-bold warning--text mt-1 mt-sm-2">
              {{ todayMealsCount }}
            </div>
          </v-card>
        </v-col>
      </v-row>

      <v-row class="mt-3 mt-sm-4">
        <v-col cols="12">
          <v-card elevation="2" class="pa-3 pa-sm-4">
            <h2 class="text-subtitle-1 text-sm-h6 font-weight-bold mb-2 mb-sm-4">
              ⚡ Быстрые действия
            </h2>
            <div class="d-flex ga-2 ga-sm-4 flex-wrap">
              <v-btn
                color="primary"
                size="large"
                density="comfortable"
                prepend-icon="mdi-plus"
                @click="$router.push('/workouts')"
                class="flex-grow-1 flex-sm-grow-0"
                style="min-height: 56px; font-size: 1.1rem; min-width: 180px"
              >
                Добавить упражнение
              </v-btn>
              <v-btn
                color="success"
                size="large"
                density="comfortable"
                prepend-icon="mdi-food-apple"
                @click="$router.push('/nutrition')"
                class="flex-grow-1 flex-sm-grow-0"
                style="min-height: 56px; font-size: 1.1rem; min-width: 180px"
              >
                Добавить прием пищи
              </v-btn>
              <v-btn
                color="info"
                size="large"
                density="comfortable"
                prepend-icon="mdi-chart-line"
                @click="$router.push('/profile')"
                class="flex-grow-1 flex-sm-grow-0"
                style="min-height: 56px; font-size: 1.1rem; min-width: 180px"
              >
                Моя статистика
              </v-btn>
            </div>
          </v-card>
        </v-col>
      </v-row>

      <v-row class="mt-2 mt-sm-4">
        <v-col cols="12" md="6">
          <v-card elevation="2" class="pa-3 pa-sm-4">
            <h2 class="text-subtitle-1 text-sm-h6 font-weight-bold mb-2 mb-sm-4">
              📈 Прогресс за {{ formatDate(selectedDate) }}
            </h2>
            <div class="mb-3 mb-sm-4">
              <div class="d-flex justify-space-between mb-1 text-caption text-sm-body-2">
                <span>Упражнения выполнены</span>
                <span>{{ todayWorkoutsCount }} из 3</span>
              </div>
              <v-progress-linear
                :model-value="workoutProgress"
                color="primary"
                height="8"
                rounded
              />
            </div>
            <div>
              <div class="d-flex justify-space-between mb-1 text-caption text-sm-body-2">
                <span>Калории</span>
                <span>{{ totalCalories }} / 2500 ккал</span>
              </div>
              <v-progress-linear
                :model-value="caloriesProgress"
                color="success"
                height="8"
                rounded
              />
            </div>
          </v-card>
        </v-col>
        <v-col cols="12" md="6" class="mt-2 mt-md-0">
          <v-card elevation="2" class="pa-3 pa-sm-4 text-center">
            <h2 class="text-subtitle-1 text-sm-h6 font-weight-bold mb-2 mb-sm-4">
              🎯 Прогресс дня
            </h2>
            <v-progress-circular
              :model-value="dayProgress"
              color="primary"
              :size="120"
              :width="12"
              class="mb-2"
            >
              <span class="text-h5 text-sm-h4">{{ Math.round(dayProgress) }}%</span>
            </v-progress-circular>
            <div class="text-caption text-grey">{{ formatDate(selectedDate) }}</div>
          </v-card>
        </v-col>
      </v-row>

      <!-- Детальный список за выбранную дату -->
      <v-row class="mt-2 mt-sm-4">
        <v-col cols="12" md="6">
          <v-card elevation="2" class="pa-3 pa-sm-4">
            <h3 class="text-subtitle-1 font-weight-bold mb-2">
              💪 Упражнения за {{ formatDate(selectedDate) }}
            </h3>
            <div v-if="getWorkoutsByDate.length === 0" class="text-center pa-4 text-grey">
              Нет упражнений за этот день
            </div>
            <div
              v-for="workout in getWorkoutsByDate"
              :key="workout.id"
              class="d-flex justify-space-between align-center pa-2 border-bottom"
            >
              <div>
                <div class="font-weight-bold">{{ workout.name }}</div>
                <div class="text-caption text-grey">
                  {{ workout.sets }} × {{ workout.reps }} × {{ workout.weight || 0 }} кг
                </div>
              </div>
              <v-chip size="small" color="info">{{ workout.workoutDate?.split('T')[0] }}</v-chip>
            </div>
          </v-card>
        </v-col>

        <v-col cols="12" md="6">
          <v-card elevation="2" class="pa-3 pa-sm-4">
            <h3 class="text-subtitle-1 font-weight-bold mb-2">
              🥗 Питание за {{ formatDate(selectedDate) }}
            </h3>
            <div v-if="getMealsByDate.length === 0" class="text-center pa-4 text-grey">
              Нет записей о питании за этот день
            </div>
            <div
              v-for="meal in getMealsByDate"
              :key="meal.id"
              class="d-flex justify-space-between align-center pa-2 border-bottom"
            >
              <div>
                <div class="font-weight-bold">{{ meal.name }}</div>
                <div class="text-caption text-grey">{{ meal.calories }} ккал</div>
              </div>
              <v-chip size="small" color="success">{{ getMealTypeLabel(meal.mealType) }}</v-chip>
            </div>
          </v-card>
        </v-col>
      </v-row>
    </template>
  </div>
</template>

<script setup>
import { onMounted, computed, ref } from 'vue'
import { useWorkoutStore } from '../stores/modules/workouts'
import { useNutritionStore } from '../stores/modules/nutrition'

const workoutStore = useWorkoutStore()
const nutritionStore = useNutritionStore()
const loading = ref(true)

// Дата для просмотра
const selectedDate = ref(new Date().toISOString().split('T')[0])

// Функции для работы с датой
const formatDate = (date) => {
  if (!date) return ''
  const d = new Date(date)
  return d.toLocaleDateString('ru-RU', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

const changeDate = (days) => {
  const date = new Date(selectedDate.value)
  date.setDate(date.getDate() + days)
  selectedDate.value = date.toISOString().split('T')[0]
  loadData()
}

const resetDate = () => {
  selectedDate.value = new Date().toISOString().split('T')[0]
  loadData()
}

const getMealTypeLabel = (type) => {
  const labels = {
    breakfast: 'Завтрак',
    lunch: 'Обед',
    dinner: 'Ужин',
    snack: 'Перекус',
  }
  return labels[type] || type
}

// Получаем данные за выбранную дату
const getWorkoutsByDate = computed(() => {
  const workouts = workoutStore.workouts || []
  return workouts.filter((w) => w.workoutDate?.split('T')[0] === selectedDate.value)
})

const getMealsByDate = computed(() => {
  const meals = nutritionStore.meals || []
  return meals.filter((m) => m.mealDate?.split('T')[0] === selectedDate.value)
})

const todayWorkoutsCount = computed(() => getWorkoutsByDate.value.length)
const todayMealsCount = computed(() => getMealsByDate.value.length)

const totalCalories = computed(() => {
  return getMealsByDate.value.reduce((sum, meal) => sum + (meal.calories || 0), 0)
})

const workoutProgress = computed(() => Math.min((todayWorkoutsCount.value / 3) * 100, 100))
const caloriesProgress = computed(() => Math.min((totalCalories.value / 2500) * 100, 100))
const dayProgress = computed(() => (workoutProgress.value + caloriesProgress.value) / 2)

const loadData = async () => {
  loading.value = true
  try {
    await Promise.all([workoutStore.fetchWorkouts(), nutritionStore.fetchMeals()])
  } catch (error) {
    console.error('Error loading data:', error)
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  await loadData()
})
</script>

<style scoped>
.h-100 {
  height: 100%;
}
.border-bottom {
  border-bottom: 1px solid rgba(0, 0, 0, 0.05);
}
</style>
