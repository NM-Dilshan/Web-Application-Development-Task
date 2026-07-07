import axios from 'axios'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api'
})

api.interceptors.request.use((config) => config)

api.interceptors.response.use(
  (response) => response,
  (error) => Promise.reject(error.response?.data?.message || error.message)
)

export default api
