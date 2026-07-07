import { Navigate, Route, Routes } from 'react-router-dom'
import AppLayout from '../layouts/AppLayout'
import OrdersPage from '../pages/OrdersPage'
import OrderPage from '../pages/OrderPage'
import ReferencePage from '../pages/ReferencePage'
import NotFoundPage from '../pages/NotFoundPage'

export default function AppRoutes() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route index element={<OrdersPage />} />
        <Route path="orders/new" element={<OrderPage mode="create" />} />
        <Route path="orders/:id/edit" element={<OrderPage mode="edit" />} />
        <Route path="reference" element={<ReferencePage />} />
        <Route path="404" element={<NotFoundPage />} />
        <Route path="*" element={<Navigate to="/404" replace />} />
      </Route>
    </Routes>
  )
}
