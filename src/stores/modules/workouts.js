import { defineStore } from 'pinia'
import { workoutApi } from '../../api/workouts'

export const useWorkoutStore = defineStore('workouts', {
  state: () => ({
    workouts: [],
    loading: false,
    error: null,
  }),
  getters: {
    getTodayWorkouts: (state) => {
      const today = new Date().toISOString().split('T')[0]
      if (!state.workouts) return []
      return state.workouts.filter((w) => w.workoutDate?.split('T')[0] === today)
    },
    getWeekWorkouts: (state) => {
      const now = new Date()
      const weekAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000)
      if (!state.workouts) return []
      return state.workouts.filter((w) => new Date(w.workoutDate) >= weekAgo)
    },
  },
  actions: {
    async fetchWorkouts() {
      this.loading = true
      try {
        const response = await workoutApi.getAll()
        this.workouts = response.data
        this.error = null
      } catch (error) {
        this.error = error.message
        this.workouts = []
      } finally {
        this.loading = false
      }
    },
    async addWorkout(workoutData) {
      try {
        const response = await workoutApi.create(workoutData)
        this.workouts.push(response.data)
        return response.data
      } catch (error) {
        console.error('Error adding workout:', error)
        throw error
      }
    },
    async deleteWorkout(id) {
      try {
        await workoutApi.delete(id)
        this.workouts = this.workouts.filter((w) => w.id !== id)
      } catch (error) {
        console.error('Error deleting workout:', error)
        throw error
      }
    },
  },
})
