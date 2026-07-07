import { useEffect } from 'react'
import { useDispatch, useSelector } from 'react-redux'
import Spinner from '../components/Spinner'
import { fetchCustomers } from '../redux/slices/customerSlice'
import { fetchItems } from '../redux/slices/itemSlice'

export default function ReferencePage() {
  const dispatch = useDispatch()
  const { items: customers, loading: customerLoading } = useSelector((state) => state.customers)
  const { items, loading: itemLoading } = useSelector((state) => state.items)

  useEffect(() => {
    dispatch(fetchCustomers())
    dispatch(fetchItems())
  }, [dispatch])

  return (
    <div className="grid gap-6 lg:grid-cols-2">
      <section className="rounded-3xl bg-white p-6 shadow-soft">
        <h2 className="text-xl font-semibold">Customers</h2>
        {customerLoading ? <Spinner /> : <div className="mt-4 space-y-2 text-sm">{customers.map((customer) => <div key={customer.clientId || customer.ClientId}>{customer.customerName || customer.CustomerName}</div>)}</div>}
      </section>
      <section className="rounded-3xl bg-white p-6 shadow-soft">
        <h2 className="text-xl font-semibold">Items</h2>
        {itemLoading ? <Spinner /> : <div className="mt-4 space-y-2 text-sm">{items.map((item) => <div key={item.itemId || item.ItemId}>{item.itemCode || item.ItemCode} - {item.description || item.Description}</div>)}</div>}
      </section>
    </div>
  )
}
