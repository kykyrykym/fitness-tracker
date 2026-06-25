<template>
  <div>
    <div class="page-header">
      <h1 class="page-title">💪 Мои упражнения</h1>
      <v-btn
        color="primary"
        prepend-icon="mdi-plus"
        @click="showAddForm = true"
        size="large"
        class="add-btn"
      >
        Добавить упражнение
      </v-btn>
    </div>

    <v-dialog v-model="showAddForm" max-width="600">
      <v-card>
        <v-card-title class="text-h5">Новое упражнение</v-card-title>
        <v-card-text>
          <v-form @submit.prevent="addWorkout">
            <v-text-field
              v-model="newWorkout.name"
              label="Название упражнения"
              placeholder="Например: Приседания"
              required
              variant="outlined"
            />

            <v-row>
              <v-col cols="12" sm="4">
                <v-text-field
                  v-model.number="newWorkout.sets"
                  label="Подходы"
                  type="number"
                  required
                  min="1"
                  variant="outlined"
                />
              </v-col>
              <v-col cols="12" sm="4">
                <v-text-field
                  v-model.number="newWorkout.reps"
                  label="Повторения"
                  type="number"
                  required
                  min="1"
                  variant="outlined"
                />
              </v-col>
              <v-col cols="12" sm="4">
                <v-text-field
                  v-model.number="newWorkout.weight"
                  label="Вес (кг)"
                  type="number"
                  step="0.5"
                  variant="outlined"
                />
              </v-col>
            </v-row>

            <v-text-field
              v-model="newWorkout.notes"
              label="Заметки"
              placeholder="Например: Хорошая тренировка"
              variant="outlined"
            />

            <v-text-field
              v-model="newWorkout.workoutDate"
              label="Дата тренировки"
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

    <v-row v-if="loading" justify="center" class="pa-8">
      <v-progress-circular indeterminate color="primary" size="48" />
    </v-row>

    <v-row v-else-if="workouts.length === 0">
      <v-col cols="12">
        <v-card class="pa-8 text-center">
          <v-icon icon="mdi-emoticon-happy" size="48" color="grey" />
          <div class="text-h6 text-grey mt-4">Нет упражнений. Добавь первое!</div>
        </v-card>
      </v-col>
    </v-row>

    <v-row v-else>
      <v-col v-for="workout in workouts" :key="workout.id" cols="12" sm="6" lg="4" xl="3">
        <v-card elevation="2" class="pa-4 h-100">
          <div class="d-flex justify-space-between align-start">
            <div>
              <div class="text-h6 font-weight-bold">{{ workout.name }}</div>
              <v-chip size="small" color="info" class="mt-1">
                {{ new Date(workout.workoutDate).toLocaleDateString() }}
              </v-chip>
            </div>
          </div>

          <div class="mt-4 d-flex ga-4 flex-wrap">
            <div>
              <div class="text-caption text-grey">Подходы</div>
              <div class="text-h6">{{ workout.sets }}</div>
            </div>
            <div>
              <div class="text-caption text-grey">Повторения</div>
              <div class="text-h6">{{ workout.reps }}</div>
            </div>
            <div>
              <div class="text-caption text-grey">Вес</div>
              <div class="text-h6">{{ workout.weight || 0 }} кг</div>
            </div>
          </div>

          <v-btn
            color="error"
            variant="tonal"
            size="small"
            class="mt-4"
            @click="deleteWorkout(workout.id)"
          >
            <v-icon start>mdi-delete</v-icon>
            Удалить
          </v-btn>
        </v-card>
      </v-col>
    </v-row>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useWorkoutStore } from '../stores/modules/workouts'

const workoutStore = useWorkoutStore()
const loading = ref(true)
const showAddForm = ref(false)

const workouts = computed(() => workoutStore.workouts || [])

const newWorkout = ref({
  name: '',
  sets: 3,
  reps: 10,
  weight: 0,
  notes: '',
  workoutDate: new Date().toISOString().split('T')[0],
})

const addWorkout = async () => {
  try {
    const data = {
      name: newWorkout.value.name,
      sets: Number(newWorkout.value.sets),
      reps: Number(newWorkout.value.reps),
      weight: Number(newWorkout.value.weight || 0),
      workoutDate: new Date(newWorkout.value.workoutDate).toISOString(),
      notes: newWorkout.value.notes || '',
    }

    await workoutStore.addWorkout(data)
    newWorkout.value = {
      name: '',
      sets: 3,
      reps: 10,
      weight: 0,
      notes: '',
      workoutDate: new Date().toISOString().split('T')[0],
    }
    showAddForm.value = false
  } catch (error) {
    console.error('Ошибка добавления:', error)
    alert('Ошибка при добавлении упражнения: ' + error.message)
  }
}

const deleteWorkout = async (id) => {
  if (confirm('Удалить упражнение?')) {
    await workoutStore.deleteWorkout(id)
  }
}

onMounted(async () => {
  await workoutStore.fetchWorkouts()
  loading.value = false
})
</script>

<style scoped>
.h-100 {
  height: 100%;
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
