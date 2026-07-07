import { createAsyncThunk, createSlice } from '@reduxjs/toolkit'
import api from '../../services/api'

export const fetchOrders = createAsyncThunk('orders/fetch', async (query = {}) => {
  const response = await api.get('/orders', { params: query })
  return response.data
})

export const fetchOrderById = createAsyncThunk('orders/fetchById', async (id) => {
  const response = await api.get(`/orders/${id}`)
  return response.data
})

export const createOrder = createAsyncThunk('orders/create', async (payload) => {
  const response = await api.post('/orders', payload)
  return response.data
})

export const updateOrder = createAsyncThunk('orders/update', async ({ id, payload }) => {
  const response = await api.put(`/orders/${id}`, payload)
  return response.data
})

export const deleteOrder = createAsyncThunk('orders/delete', async (id) => {
  await api.delete(`/orders/${id}`)
  return id
})

const orderSlice = createSlice({
  name: 'orders',
  initialState: {
    list: { items: [], totalCount: 0, pageNumber: 1, pageSize: 10 },
    current: null,
    loading: false,
    error: null
  },
  reducers: {
    clearCurrentOrder(state) {
      state.current = null
    }
  },
  extraReducers: (builder) => {
    const setPending = (state) => {
      state.loading = true
      state.error = null
    }

    const setRejected = (state, action) => {
      state.loading = false
      state.error = action.error.message
    }

    builder
      .addCase(fetchOrders.pending, setPending)
      .addCase(fetchOrders.fulfilled, (state, action) => {
        state.loading = false
        state.list = action.payload
      })
      .addCase(fetchOrders.rejected, setRejected)
      .addCase(fetchOrderById.pending, setPending)
      .addCase(fetchOrderById.fulfilled, (state, action) => {
        state.loading = false
        state.current = action.payload
      })
      .addCase(fetchOrderById.rejected, setRejected)
      .addCase(createOrder.pending, setPending)
      .addCase(createOrder.fulfilled, (state, action) => {
        state.loading = false
        state.current = action.payload
      })
      .addCase(createOrder.rejected, setRejected)
      .addCase(updateOrder.pending, setPending)
      .addCase(updateOrder.fulfilled, (state, action) => {
        state.loading = false
        state.current = action.payload
      })
      .addCase(updateOrder.rejected, setRejected)
      .addCase(deleteOrder.pending, setPending)
      .addCase(deleteOrder.fulfilled, (state) => {
        state.loading = false
      })
      .addCase(deleteOrder.rejected, setRejected)
  }
})

export const { clearCurrentOrder } = orderSlice.actions
export default orderSlice.reducer
