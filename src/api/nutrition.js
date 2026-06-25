import apiClient from './axios'

export const nutritionApi = {
  getAll() {
    return apiClient.get('/Nutrition')
  },
  getToday() {
    return apiClient.get('/Nutrition/today')
  },
  getByDate(date) {
    return apiClient.get(`/Nutrition/date/${date}`)
  },
  getSummary() {
    return apiClient.get('/Nutrition/summary')
  },
  create(data) {
    return apiClient.post('/Nutrition', data)
  },
  delete(id) {
    return apiClient.delete(`/Nutrition/${id}`)
  },
}
