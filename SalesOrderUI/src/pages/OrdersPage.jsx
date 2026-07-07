import { useEffect, useMemo, useState } from 'react'
import { useDispatch, useSelector } from 'react-redux'
import { Link, useNavigate } from 'react-router-dom'
import { FaPlus, FaTimes } from 'react-icons/fa'
import Spinner from '../components/Spinner'
import ConfirmDialog from '../components/ConfirmDialog'
import EmptyState from '../components/EmptyState'
import { deleteOrder, fetchOrders } from '../redux/slices/orderSlice'
import { useDebouncedValue } from '../hooks/useDebouncedValue'
import { toast } from 'react-toastify'

export default function OrdersPage() {
  const dispatch = useDispatch()
  const navigate = useNavigate()
  const { list, loading } = useSelector((state) => state.orders)
  const [customerSearch, setCustomerSearch] = useState('')
  const [orderNumberSearch, setOrderNumberSearch] = useState('')
  const [sortBy, setSortBy] = useState('date')
  const [sortDirection, setSortDirection] = useState('desc')
  const [pageNumber, setPageNumber] = useState(1)
  const [deleteTarget, setDeleteTarget] = useState(null)

  const debouncedCustomer = useDebouncedValue(customerSearch)
  const debouncedOrderNumber = useDebouncedValue(orderNumberSearch)

  useEffect(() => {
    dispatch(fetchOrders({ search: debouncedCustomer, orderNumber: debouncedOrderNumber, sortBy, sortDirection, pageNumber, pageSize: 10 }))
  }, [dispatch, debouncedCustomer, debouncedOrderNumber, sortBy, sortDirection, pageNumber])

  const totalPages = useMemo(() => Math.max(1, Math.ceil((list.totalCount || 0) / (list.pageSize || 10))), [list])

  const handleDelete = async () => {
    if (!deleteTarget) return
    try {
      await dispatch(deleteOrder(deleteTarget.orderId)).unwrap()
      toast.success('Order deleted')
      setDeleteTarget(null)
      dispatch(fetchOrders({ search: debouncedCustomer, orderNumber: debouncedOrderNumber, sortBy, sortDirection, pageNumber, pageSize: 10 }))
    } catch (error) {
      toast.error(error)
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 rounded-3xl bg-white p-6 shadow-soft lg:flex-row lg:items-center lg:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-slate-900">Sales Orders</h2>
          <p className="mt-1 text-sm text-slate-500">Search, sort, paginate, edit, and delete orders from one screen.</p>
        </div>
        <Link to="/orders/new" className="inline-flex items-center justify-center gap-2 rounded-2xl bg-brand-600 px-5 py-3 text-sm font-semibold text-white">
          <FaPlus /> Add New
        </Link>
      </div>

      <div className="grid gap-4 rounded-3xl bg-white p-6 shadow-soft md:grid-cols-2 xl:grid-cols-4">
        <input className="rounded-2xl border border-slate-200 px-4 py-3 outline-none focus:border-brand-500" placeholder="Search by customer" value={customerSearch} onChange={(event) => { setCustomerSearch(event.target.value); setPageNumber(1) }} />
        <input className="rounded-2xl border border-slate-200 px-4 py-3 outline-none focus:border-brand-500" placeholder="Search by order number" value={orderNumberSearch} onChange={(event) => { setOrderNumberSearch(event.target.value); setPageNumber(1) }} />
        <select className="rounded-2xl border border-slate-200 px-4 py-3 outline-none focus:border-brand-500" value={sortBy} onChange={(event) => setSortBy(event.target.value)}>
          <option value="date">Sort by Date</option>
          <option value="customer">Sort by Customer</option>
          <option value="subtotal">Sort by Subtotal</option>
          <option value="tax">Sort by Tax</option>
          <option value="grandtotal">Sort by Grand Total</option>
        </select>
        <select className="rounded-2xl border border-slate-200 px-4 py-3 outline-none focus:border-brand-500" value={sortDirection} onChange={(event) => setSortDirection(event.target.value)}>
          <option value="desc">Descending</option>
          <option value="asc">Ascending</option>
        </select>
      </div>

      {loading ? <Spinner /> : list.items.length === 0 ? <EmptyState title="No orders yet" subtitle="Create the first sales order to get started." action={<Link to="/orders/new" className="rounded-xl bg-brand-600 px-4 py-2 text-sm font-semibold text-white">Create Order</Link>} /> : (
        <div className="overflow-hidden rounded-3xl bg-white shadow-soft">
          <table className="min-w-full divide-y divide-slate-200">
            <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wide text-slate-500">
              <tr>
                <th className="px-6 py-4">Order No</th>
                <th className="px-6 py-4">Customer</th>
                <th className="px-6 py-4">Date</th>
                <th className="px-6 py-4">Subtotal</th>
                <th className="px-6 py-4">Tax</th>
                <th className="px-6 py-4">Grand Total</th>
                <th className="px-6 py-4">Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {list.items.map((order) => (
                <tr key={order.orderId} className="cursor-pointer hover:bg-brand-50/40" onDoubleClick={() => navigate(`/orders/${order.orderId}/edit`)}>
                  <td className="px-6 py-4 font-semibold text-slate-900">#{order.orderId}</td>
                  <td className="px-6 py-4">{order.customerName}</td>
                  <td className="px-6 py-4">{new Date(order.orderDate).toLocaleDateString()}</td>
                  <td className="px-6 py-4">{order.subTotal.toFixed(2)}</td>
                  <td className="px-6 py-4">{order.taxTotal.toFixed(2)}</td>
                  <td className="px-6 py-4 font-semibold text-brand-700">{order.grandTotal.toFixed(2)}</td>
                  <td className="px-6 py-4">
                    <button className="inline-flex items-center gap-2 rounded-xl border border-rose-200 px-3 py-2 text-sm font-medium text-rose-600" onClick={(event) => { event.stopPropagation(); setDeleteTarget(order) }}>
                      <FaTimes /> Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <div className="flex items-center justify-between rounded-3xl bg-white px-6 py-4 shadow-soft">
        <div className="text-sm text-slate-500">Page {pageNumber} of {totalPages}</div>
        <div className="flex gap-2">
          <button className="rounded-xl border border-slate-200 px-4 py-2 text-sm disabled:opacity-50" disabled={pageNumber <= 1} onClick={() => setPageNumber((current) => current - 1)}>Previous</button>
          <button className="rounded-xl border border-slate-200 px-4 py-2 text-sm disabled:opacity-50" disabled={pageNumber >= totalPages} onClick={() => setPageNumber((current) => current + 1)}>Next</button>
        </div>
      </div>

      <ConfirmDialog open={Boolean(deleteTarget)} title="Delete order" message={`Are you sure you want to delete order #${deleteTarget?.orderId}?`} onConfirm={handleDelete} onCancel={() => setDeleteTarget(null)} />
    </div>
  )
}
