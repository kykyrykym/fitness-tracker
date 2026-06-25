import apiClient from './axios'

export const authApi = {
  register(data) {
    return apiClient.post('/Auth/register', data)
  },
  login(data) {
    return apiClient.post('/Auth/login', data)
  },
}
