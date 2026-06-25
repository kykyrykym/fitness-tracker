<template>
  <div class="nutrition-page">
    <div class="page-header">
      <h1 class="page-title">🥗 Дневник питания</h1>
      <v-btn
        color="primary"
        prepend-icon="mdi-plus"
        @click="showAddForm = true"
        size="large"
        class="add-btn"
      >
        Добавить прием пищи
      </v-btn>
    </div>

    <v-dialog v-model="showAddForm" max-width="600">
      <v-card>
        <v-card-title class="text-h5">Новый прием пищи</v-card-title>
        <v-card-text>
          <v-form @submit.prevent="addMeal">
            <v-text-field
              v-model="newMeal.name"
              label="Название блюда"
              placeholder="Например: Овсянка"
              required
              variant="outlined"
            />
            <v-select
              v-model="newMeal.mealType"
              label="Тип приема"
              :items="mealTypes"
              variant="outlined"
            />
            <v-row>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model.number="newMeal.calories"
                  label="Калории"
                  type="number"
                  required
                  min="0"
                  variant="outlined"
                />
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model.number="newMeal.proteins"
                  label="Белки (г)"
                  type="number"
                  step="0.1"
                  variant="outlined"
                />
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model.number="newMeal.fats"
                  label="Жиры (г)"
                  type="number"
                  step="0.1"
                  variant="outlined"
                />
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model.number="newMeal.carbs"
                  label="Углеводы (г)"
                  type="number"
                  step="0.1"
                  variant="outlined"
                />
              </v-col>
            </v-row>

            <v-text-field
              v-model="newMeal.mealDate"
              label="Дата приема"
              type="date"
              variant="outlined"
            />

            <v-card-actions>
              <v-btn type="submit" color="success" size="large">Сохранить</v-btn>
              <v-btn @click="showAddForm = false" size="large">Отмена</v-btn>
            </v-card-actions>
          </v-form>
        </v-card-text>
      </v-card>
    </v-dialog>

    <v-row>
      <v-col cols="12">
        <v-card elevation="2" class="pa-4 mb-4">
          <h3 class="text-h6 font-weight-bold mb-4">📊 Итоги за сегодня</h3>
          <v-row>
            <v-col cols="6" sm="3">
              <v-card color="primary" variant="tonal" class="pa-3 text-center">
                <div class="text-caption text-grey">Калории</div>
                <div class="text-h5 font-weight-bold">{{ totalCalories }} ккал</div>
              </v-card>
            </v-col>
            <v-col cols="6" sm="3">
              <v-card color="success" variant="tonal" class="pa-3 text-center">
                <div class="text-caption text-grey">Белки</div>
                <div class="text-h5 font-weight-bold">{{ totalProteins }} г</div>
              </v-card>
            </v-col>
            <v-col cols="6" sm="3">
              <v-card color="warning" variant="tonal" class="pa-3 text-center">
                <div class="text-caption text-grey">Жиры</div>
                <div class="text-h5 font-weight-bold">{{ totalFats }} г</div>
              </v-card>
            </v-col>
            <v-col cols="6" sm="3">
              <v-card color="info" variant="tonal" class="pa-3 text-center">
                <div class="text-caption text-grey">Углеводы</div>
                <div class="text-h5 font-weight-bold">{{ totalCarbs }} г</div>
              </v-card>
            </v-col>
          </v-row>
        </v-card>
      </v-col>
    </v-row>

    <v-row v-if="loading" justify="center" class="pa-8">
      <v-progress-circular indeterminate color="primary" size="48" />
    </v-row>

    <v-row v-else-if="meals.length === 0">
      <v-col cols="12">
        <v-card class="pa-8 text-center">
          <v-icon icon="mdi-emoticon-happy" size="48" color="grey" />
          <div class="text-h6 text-grey mt-4">Нет записей о питании. Добавь первую!</div>
        </v-card>
      </v-col>
    </v-row>

    <v-row v-else>
      <v-col v-for="meal in meals" :key="meal.id" cols="12">
        <v-card elevation="2" class="pa-4">
          <v-row>
            <v-col cols="12" md="4">
              <div class="d-flex align-center ga-2">
                <v-icon :color="getMealColor(meal.mealType)" size="24">
                  {{ getMealIcon(meal.mealType) }}
                </v-icon>
                <div>
                  <div class="text-h6 font-weight-bold">{{ meal.name }}</div>
                  <v-chip size="small" color="info" class="mt-1">
                    {{ getMealTypeLabel(meal.mealType) }}
                  </v-chip>
                  <v-chip size="small" color="grey" class="mt-1 ml-1">
                    {{ new Date(meal.mealDate).toLocaleDateString() }}
                  </v-chip>
                </div>
              </div>
            </v-col>
            <v-col cols="6" md="2">
              <div class="text-caption text-grey">Калории</div>
              <div class="text-subtitle-1 font-weight-bold">🔥 {{ meal.calories || 0 }}</div>
            </v-col>
            <v-col cols="6" md="2">
              <div class="text-caption text-grey">Белки</div>
              <div class="text-subtitle-1 font-weight-bold">💪 {{ meal.proteins || 0 }}г</div>
            </v-col>
            <v-col cols="6" md="2">
              <div class="text-caption text-grey">Жиры</div>
              <div class="text-subtitle-1 font-weight-bold">🧈 {{ meal.fats || 0 }}г</div>
            </v-col>
            <v-col cols="6" md="2">
              <div class="text-caption text-grey">Углеводы</div>
              <div class="text-subtitle-1 font-weight-bold">🌾 {{ meal.carbs || 0 }}г</div>
            </v-col>
          </v-row>
          <v-divider class="my-2" />
          <div class="d-flex justify-end">
            <v-btn color="error" variant="tonal" size="small" @click="deleteMeal(meal.id)">
              <v-icon start size="small">mdi-delete</v-icon>
              Удалить
            </v-btn>
          </div>
        </v-card>
      </v-col>
    </v-row>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useNutritionStore } from '../stores/modules/nutrition'

const nutritionStore = useNutritionStore()
const loading = ref(true)
const showAddForm = ref(false)

const meals = computed(() => nutritionStore.meals || [])

const todayMeals = computed(() => {
  const today = new Date().toISOString().split('T')[0]
  return meals.value.filter((m) => m.mealDate?.split('T')[0] === today)
})

const totalCalories = computed(() =>
  todayMeals.value.reduce((sum, m) => sum + (m.calories || 0), 0),
)
const totalProteins = computed(() =>
  todayMeals.value.reduce((sum, m) => sum + (m.proteins || 0), 0),
)
const totalFats = computed(() => todayMeals.value.reduce((sum, m) => sum + (m.fats || 0), 0))
const totalCarbs = computed(() => todayMeals.value.reduce((sum, m) => sum + (m.carbs || 0), 0))

const mealTypes = [
  { title: '🍳 Завтрак', value: 'breakfast' },
  { title: '🍲 Обед', value: 'lunch' },
  { title: '🍝 Ужин', value: 'dinner' },
  { title: '🍎 Перекус', value: 'snack' },
]

const newMeal = ref({
  name: '',
  mealType: 'breakfast',
  calories: 0,
  proteins: 0,
  fats: 0,
  carbs: 0,
  mealDate: new Date().toISOString().split('T')[0],
})

const getMealTypeLabel = (type) => {
  const found = mealTypes.find((m) => m.value === type)
  return found ? found.title : type
}

const getMealIcon = (type) => {
  const icons = {
    breakfast: 'mdi-egg',
    lunch: 'mdi-silverware-fork-knife',
    dinner: 'mdi-food',
    snack: 'mdi-apple',
  }
  return icons[type] || 'mdi-food'
}

const getMealColor = (type) => {
  const colors = { breakfast: 'warning', lunch: 'primary', dinner: 'info', snack: 'success' }
  return colors[type] || 'grey'
}

const addMeal = async () => {
  try {
    const data = {
      name: newMeal.value.name,
      mealType: newMeal.value.mealType,
      calories: Number(newMeal.value.calories || 0),
      proteins: Number(newMeal.value.proteins || 0),
      carbs: Number(newMeal.value.carbs || 0),
      fats: Number(newMeal.value.fats || 0),
      mealDate: new Date(newMeal.value.mealDate).toISOString(),
    }

    await nutritionStore.addMeal(data)
    newMeal.value = {
      name: '',
      mealType: 'breakfast',
      calories: 0,
      proteins: 0,
      fats: 0,
      carbs: 0,
      mealDate: new Date().toISOString().split('T')[0],
    }
    showAddForm.value = false
  } catch (error) {
    console.error('Ошибка добавления:', error)
    alert('Ошибка при добавлении приема пищи: ' + error.message)
  }
}

const deleteMeal = async (id) => {
  if (confirm('Удалить прием пищи?')) {
    await nutritionStore.deleteMeal(id)
  }
}

onMounted(async () => {
  await nutritionStore.fetchMeals()
  loading.value = false
})
</script>

<style scoped>
.nutrition-page {
  animation: fadeIn 0.3s;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
  flex-wrap: wrap;
  gap: 12px;
}
.page-title {
  font-size: 2rem;
  font-weight: 700;
  margin: 0;
  color: #2d3748;
}
.add-btn {
  min-width: 200px;
  flex-shrink: 0;
}
@media (max-width: 768px) {
  .page-header {
    flex-direction: column;
    align-items: stretch;
    gap: 16px;
  }
  .page-title {
    font-size: 1.5rem;
    text-align: center;
  }
  .add-btn {
    width: 100%;
    min-width: unset;
    justify-content: center;
  }
}
@media (max-width: 480px) {
  .page-title {
    font-size: 1.3rem;
  }
}
</style>
