import { defineStore } from 'pinia'
import { nutritionApi } from '../../api/nutrition'

export const useNutritionStore = defineStore('nutrition', {
  state: () => ({
    meals: [],
    loading: false,
    error: null
  }),

  getters: {
    getTodayMeals: (state) => {
      const today = new Date().toISOString().split('T')[0]
      if (!state.meals || state.meals.length === 0) return []
      return state.meals.filter(m => m.mealDate?.split('T')[0] === today)
    },

    getTotalCaloriesToday: (state) => {
      const today = new Date().toISOString().split('T')[0]
      if (!state.meals || state.meals.length === 0) return 0
      const todayMeals = state.meals.filter(m => m.mealDate?.split('T')[0] === today)
      return todayMeals.reduce((sum, meal) => sum + (meal.calories || 0), 0)
    }
  },

  actions: {
    async fetchMeals() {
      this.loading = true
      try {
        const response = await nutritionApi.getAll()
        this.meals = response.data || []
        this.error = null
      } catch (error) {
        this.error = error.message
        this.meals = []
      } finally {
        this.loading = false
      }
    },

    async addMeal(mealData) {
      try {
        const response = await nutritionApi.create(mealData)
        this.meals.push(response.data)
        return response.data
      } catch (error) {
        console.error('Error adding meal:', error)
        throw error
      }
    },

    async deleteMeal(id) {
      try {
        await nutritionApi.delete(id)
        this.meals = this.meals.filter(m => m.id !== id)
      } catch (error) {
        console.error('Error deleting meal:', error)
        throw error
      }
    }
  }
})