import apiClient from './axios'

export const workoutApi = {
  getAll() {
    return apiClient.get('/Workouts')
  },
  getToday() {
    return apiClient.get('/Workouts/today')
  },
  getWeek() {
    return apiClient.get('/Workouts/week')
  },
  getByDate(date) {
    return apiClient.get(`/Workouts/date/${date}`)
  },
  create(data) {
    return apiClient.post('/Workouts', data)
  },
  delete(id) {
    return apiClient.delete(`/Workouts/${id}`)
  },
}
