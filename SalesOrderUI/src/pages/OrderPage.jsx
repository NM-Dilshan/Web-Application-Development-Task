import { useEffect, useMemo, useState } from 'react'
import { useDispatch, useSelector } from 'react-redux'
import { useNavigate, useParams } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { FaPlus, FaPrint, FaSave, FaTimes, FaTrash } from 'react-icons/fa'
import { toast } from 'react-toastify'
import api from '../services/api'
import Spinner from '../components/Spinner'
import LoadingOverlay from '../components/LoadingOverlay'
import { fetchCustomers } from '../redux/slices/customerSlice'
import { fetchItems } from '../redux/slices/itemSlice'
import { createOrder, fetchOrderById, updateOrder } from '../redux/slices/orderSlice'
import { calculateLine, roundMoney } from '../utils/orderMath'

const emptyLine = () => ({ itemId: '', quantity: 1, taxRate: 0, note: '' })

export default function OrderPage({ mode }) {
  const { id } = useParams()
  const dispatch = useDispatch()
  const navigate = useNavigate()
  const { current, loading } = useSelector((state) => state.orders)
  const { items: customers } = useSelector((state) => state.customers)
  const { items } = useSelector((state) => state.items)
  const { register, handleSubmit, setValue, watch, reset } = useForm()
  const [lines, setLines] = useState([emptyLine()])
  const [itemQueries, setItemQueries] = useState([''])
  const [selectedCustomer, setSelectedCustomer] = useState(null)
  const [activeTab, setActiveTab] = useState('customer')
  const [customerDraft, setCustomerDraft] = useState({ customerName: '', address: '', city: '', phone: '', email: '' })
  const [itemDraft, setItemDraft] = useState({ itemCode: '', description: '', price: '' })

  const watchedCustomerId = watch('clientId')

  const itemOptions = useMemo(() => items.map((entry) => {
    const itemId = entry.itemId || entry.ItemId
    const itemCode = entry.itemCode || entry.ItemCode || ''
    const description = entry.description || entry.Description || ''

    return {
      itemId,
      itemCode,
      description,
      label: `${itemCode}${description ? ` - ${description}` : ''}`.trim()
    }
  }), [items])

  useEffect(() => {
    dispatch(fetchCustomers())
    dispatch(fetchItems())
  }, [dispatch])

  useEffect(() => {
    if (mode === 'edit' && id) {
      dispatch(fetchOrderById(id))
    }
  }, [dispatch, mode, id])

  useEffect(() => {
    if (current && mode === 'edit') {
      const nextLines = current.orderDetails?.length ? current.orderDetails.map((detail) => ({ itemId: detail.itemId, quantity: detail.quantity, taxRate: detail.taxRate, note: detail.note || '' })) : [emptyLine()]
      reset({ clientId: current.clientId, orderDate: current.orderDate?.slice(0, 10) || new Date().toISOString().slice(0, 10) })
      setSelectedCustomer(customers.find((customer) => (customer.clientId || customer.ClientId) === current.clientId) || null)
      setLines(nextLines)
      setItemQueries(nextLines.map((line) => {
        const selectedItem = items.find((entry) => String(entry.itemId || entry.ItemId) === String(line.itemId))
        return selectedItem ? (selectedItem.itemCode || selectedItem.ItemCode || selectedItem.description || selectedItem.Description || '') : ''
      }))
    }
  }, [current, mode, reset, customers, items])

  useEffect(() => {
    const customer = customers.find((entry) => String(entry.clientId || entry.ClientId) === String(watchedCustomerId))
    setSelectedCustomer(customer || null)
    if (customer) {
      setValue('address', customer.address || customer.Address || '')
      setValue('city', customer.city || customer.City || '')
      setValue('phone', customer.phone || customer.Phone || '')
    }
  }, [watchedCustomerId, customers, setValue])

  const resolvedTotals = useMemo(() => {
    const enriched = lines.map((line) => {
      const item = items.find((entry) => String(entry.itemId || entry.ItemId) === String(line.itemId))
      const price = Number(item?.price ?? item?.Price ?? 0)
      const quantity = Number(line.quantity || 0)
      const taxRate = Number(line.taxRate || 0)
      const amounts = calculateLine(quantity, price, taxRate)
      return { ...line, price, ...amounts }
    })

    const subTotal = roundMoney(enriched.reduce((sum, line) => sum + line.exclAmount, 0))
    const taxTotal = roundMoney(enriched.reduce((sum, line) => sum + line.taxAmount, 0))
    const grandTotal = roundMoney(subTotal + taxTotal)
    return { enriched, subTotal, taxTotal, grandTotal }
  }, [lines, items])

  const printableCustomer = customers.find((entry) => String(entry.clientId || entry.ClientId) === String(watchedCustomerId)) || selectedCustomer

  const updateLine = (index, field, value) => {
    const updated = [...lines]
    updated[index] = { ...updated[index], [field]: value }
    setLines(updated)
  }

  const syncItemSelection = (index, itemId) => {
    const selected = items.find((entry) => String(entry.itemId || entry.ItemId) === String(itemId))
    if (!selected) return

    updateLine(index, 'itemId', selected.itemId || selected.ItemId)
    setItemQueries((currentQueries) => {
      const nextQueries = [...currentQueries]
      nextQueries[index] = selected.itemCode || selected.ItemCode || selected.description || selected.Description || ''
      return nextQueries
    })
  }

  const handleItemQueryChange = (index, value) => {
    setItemQueries((currentQueries) => {
      const nextQueries = [...currentQueries]
      nextQueries[index] = value
      return nextQueries
    })

    const normalized = value.trim().toLowerCase()
    if (!normalized) {
      updateLine(index, 'itemId', '')
      return
    }

    const selected = items.find((entry) => {
      const code = String(entry.itemCode || entry.ItemCode || '').toLowerCase()
      const description = String(entry.description || entry.Description || '').toLowerCase()
      return code === normalized || description === normalized || code.includes(normalized) || description.includes(normalized)
    })

    if (selected) {
      updateLine(index, 'itemId', selected.itemId || selected.ItemId)
    }
  }

  const onSubmit = async (formData) => {
    try {
      const payload = {
        clientId: Number(formData.clientId),
        orderDate: formData.orderDate,
        orderDetails: lines.map((line) => ({
          itemId: Number(line.itemId),
          quantity: Number(line.quantity),
          taxRate: Number(line.taxRate),
          note: line.note || ''
        }))
      }

      if (mode === 'edit') {
        await dispatch(updateOrder({ id, payload })).unwrap()
        toast.success('Order updated')
      } else {
        await dispatch(createOrder(payload)).unwrap()
        toast.success('Order created')
      }

      navigate('/')
    } catch (error) {
      toast.error(error)
    }
  }

  const addLine = () => {
    setLines((currentLines) => [...currentLines, emptyLine()])
    setItemQueries((currentQueries) => [...currentQueries, ''])
    setActiveTab('items')
  }

  const removeLine = (index) => {
    setLines((currentLines) => currentLines.filter((_, currentIndex) => currentIndex !== index))
    setItemQueries((currentQueries) => currentQueries.filter((_, currentIndex) => currentIndex !== index))
  }

  const handleCustomerDraftChange = (field, value) => {
    setCustomerDraft((current) => ({ ...current, [field]: value }))
  }

  const handleItemDraftChange = (field, value) => {
    setItemDraft((current) => ({ ...current, [field]: value }))
  }

  const handleCreateCustomer = async (event) => {
    event?.preventDefault()

    if (!customerDraft.customerName.trim() || !customerDraft.address.trim() || !customerDraft.city.trim() || !customerDraft.phone.trim() || !customerDraft.email.trim()) {
      toast.error('Please fill in all customer fields.')
      return
    }

    try {
      const response = await api.post('/customers', customerDraft)
      const createdCustomer = response.data
      toast.success('Customer added')
      await dispatch(fetchCustomers())
      setValue('clientId', createdCustomer.clientId)
      setValue('address', createdCustomer.address || '')
      setValue('city', createdCustomer.city || '')
      setValue('phone', createdCustomer.phone || '')
      setSelectedCustomer(createdCustomer)
      setCustomerDraft({ customerName: '', address: '', city: '', phone: '', email: '' })
      setActiveTab('items')
    } catch (error) {
      toast.error(error)
    }
  }

  const handleCreateItem = async (event) => {
    event?.preventDefault()

    if (!itemDraft.itemCode.trim() || !itemDraft.description.trim() || !itemDraft.price) {
      toast.error('Please fill in all item fields.')
      return
    }

    try {
      const response = await api.post('/items', { ...itemDraft, price: Number(itemDraft.price) })
      const createdItem = response.data
      toast.success('Item added')
      await dispatch(fetchItems())
      setLines((currentLines) => {
        const nextLines = [...currentLines]
        const targetIndex = Math.max(0, nextLines.length - 1)
        nextLines[targetIndex] = { ...nextLines[targetIndex], itemId: createdItem.itemId }
        return nextLines
      })
      setItemQueries((currentQueries) => {
        const nextQueries = [...currentQueries]
        const targetIndex = Math.max(0, nextQueries.length - 1)
        nextQueries[targetIndex] = createdItem.itemCode || createdItem.description || ''
        return nextQueries
      })
      setItemDraft({ itemCode: '', description: '', price: '' })
      setActiveTab('items')
    } catch (error) {
      toast.error(error)
    }
  }

  return (
    <div className="space-y-6">
      <LoadingOverlay active={loading} />
      <div className="rounded-3xl bg-white p-6 shadow-soft">
        <div className="flex items-center justify-between gap-4">
          <div>
            <h2 className="text-2xl font-bold text-slate-900">{mode === 'edit' ? 'Edit Sales Order' : 'New Sales Order'}</h2>
            <p className="mt-1 text-sm text-slate-500">Modern ERP-style order entry with customer defaults and live totals.</p>
          </div>
          <button onClick={() => navigate('/')} className="inline-flex items-center gap-2 rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700">
            <FaTimes /> Cancel
          </button>
        </div>
      </div>

      {loading && !current ? <Spinner /> : (
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
          <section className="rounded-3xl bg-white p-6 shadow-soft">
            <div className="flex items-center justify-between gap-4">
              <div>
                <h3 className="text-lg font-semibold text-slate-900">Sales Order Details</h3>
                <p className="mt-1 text-sm text-slate-500">Customer, order, and item entry in a responsive modern layout.</p>
              </div>
              <button type="submit" className="inline-flex items-center gap-2 rounded-xl bg-brand-600 px-4 py-2 text-sm font-semibold text-white">
                <FaSave /> {mode === 'edit' ? 'Update' : 'Save'}
              </button>
            </div>
          </section>

          <section className="print-only rounded-3xl border border-slate-200 bg-white p-8">
            <div className="flex items-start justify-between gap-6 border-b border-slate-200 pb-6">
              <div>
                <div className="text-xs font-semibold uppercase tracking-[0.35em] text-brand-700">Enterprise ERP</div>
                <h2 className="mt-2 text-3xl font-bold text-slate-900">Sales Order Invoice</h2>
                <p className="mt-1 text-sm text-slate-500">Printed via browser window.print()</p>
              </div>
              <div className="text-right text-sm text-slate-600">
                <div className="font-semibold text-slate-900">Sales Order Management System</div>
                <div>Blue + White + Gray Professional ERP</div>
              </div>
            </div>

            <div className="mt-6 grid gap-4 md:grid-cols-2">
              <div className="rounded-2xl bg-slate-50 p-4">
                <div className="text-xs font-semibold uppercase tracking-wide text-slate-500">Customer Details</div>
                <div className="mt-2 font-semibold text-slate-900">{printableCustomer ? (printableCustomer.customerName || printableCustomer.CustomerName) : 'No customer selected'}</div>
                <div className="text-sm text-slate-600">{watch('address')}</div>
                <div className="text-sm text-slate-600">{watch('city')}</div>
                <div className="text-sm text-slate-600">{watch('phone')}</div>
              </div>
              <div className="rounded-2xl bg-slate-50 p-4 md:text-right">
                <div className="text-xs font-semibold uppercase tracking-wide text-slate-500">Order Information</div>
                <div className="mt-2 text-sm text-slate-600">Order Date: {watch('orderDate')}</div>
                <div className="text-sm text-slate-600">Order No: {mode === 'edit' ? id : 'New Order'}</div>
              </div>
            </div>

            <div className="mt-6 overflow-hidden rounded-2xl border border-slate-200">
              <table className="min-w-full text-sm">
                <thead className="bg-slate-100 text-left text-slate-600">
                  <tr>
                    <th className="px-4 py-3">Item</th>
                    <th className="px-4 py-3">Description</th>
                    <th className="px-4 py-3">Qty</th>
                    <th className="px-4 py-3">Price</th>
                    <th className="px-4 py-3">Excl.</th>
                    <th className="px-4 py-3">Tax</th>
                    <th className="px-4 py-3">Incl.</th>
                  </tr>
                </thead>
                <tbody>
                  {resolvedTotals.enriched.map((line, index) => {
                    const selectedItem = items.find((entry) => String(entry.itemId || entry.ItemId) === String(line.itemId))
                    return (
                      <tr key={index} className="border-t border-slate-200">
                        <td className="px-4 py-3">{selectedItem ? (selectedItem.itemCode || selectedItem.ItemCode) : '-'}</td>
                        <td className="px-4 py-3">{selectedItem ? (selectedItem.description || selectedItem.Description) : '-'}</td>
                        <td className="px-4 py-3">{line.quantity}</td>
                        <td className="px-4 py-3">{line.price.toFixed(2)}</td>
                        <td className="px-4 py-3">{line.exclAmount.toFixed(2)}</td>
                        <td className="px-4 py-3">{line.taxAmount.toFixed(2)}</td>
                        <td className="px-4 py-3 font-semibold text-slate-900">{line.inclAmount.toFixed(2)}</td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>

            <div className="mt-6 flex justify-end">
              <div className="w-full max-w-sm rounded-2xl bg-slate-50 p-4">
                <div className="flex justify-between py-1 text-sm"><span>Sub Total</span><span>{resolvedTotals.subTotal.toFixed(2)}</span></div>
                <div className="flex justify-between py-1 text-sm"><span>Tax Total</span><span>{resolvedTotals.taxTotal.toFixed(2)}</span></div>
                <div className="mt-2 flex justify-between border-t border-slate-200 pt-3 text-base font-semibold"><span>Grand Total</span><span>{resolvedTotals.grandTotal.toFixed(2)}</span></div>
              </div>
            </div>
          </section>

          <section className="rounded-3xl bg-white p-6 shadow-soft">
            <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
              <div>
                <div className="inline-flex rounded-2xl bg-slate-100 p-1 text-sm font-semibold text-slate-600">
                  <button type="button" onClick={() => setActiveTab('customer')} className={`rounded-xl px-4 py-2 transition ${activeTab === 'customer' ? 'bg-white text-brand-700 shadow-sm' : 'hover:text-slate-900'}`}>
                    New User
                  </button>
                  <button type="button" onClick={() => setActiveTab('items')} className={`rounded-xl px-4 py-2 transition ${activeTab === 'items' ? 'bg-white text-brand-700 shadow-sm' : 'hover:text-slate-900'}`}>
                    Add Item
                  </button>
                </div>
                <p className="mt-3 text-sm text-slate-500">Switch between customer entry and item entry while keeping the order in one form.</p>
              </div>
              {activeTab === 'items' ? (
                <button type="button" onClick={addLine} className="inline-flex items-center gap-2 rounded-xl bg-brand-600 px-4 py-2 text-sm font-semibold text-white">
                  <FaPlus /> Add Item
                </button>
              ) : (
                <button type="button" onClick={() => setActiveTab('items')} className="inline-flex items-center gap-2 rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700">
                  Continue to Items
                </button>
              )}
            </div>

            {activeTab === 'customer' ? (
              <div className="mt-6 space-y-4">
                <div>
                  <h3 className="text-lg font-semibold text-slate-900">New User</h3>
                  <p className="mt-1 text-sm text-slate-500">Create a customer that does not exist in the database, then use it on the order.</p>
                </div>
                <div className="grid gap-4 rounded-2xl border border-slate-200 bg-slate-50 p-4 md:grid-cols-2 xl:grid-cols-3">
                  <input value={customerDraft.customerName} onChange={(event) => handleCustomerDraftChange('customerName', event.target.value)} placeholder="Customer name" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <input value={customerDraft.address} onChange={(event) => handleCustomerDraftChange('address', event.target.value)} placeholder="Address" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <input value={customerDraft.city} onChange={(event) => handleCustomerDraftChange('city', event.target.value)} placeholder="City" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <input value={customerDraft.phone} onChange={(event) => handleCustomerDraftChange('phone', event.target.value)} placeholder="Phone" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <input value={customerDraft.email} onChange={(event) => handleCustomerDraftChange('email', event.target.value)} placeholder="Email" type="email" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <div className="flex items-end justify-end gap-3 xl:col-span-1">
                    <button type="button" onClick={handleCreateCustomer} className="rounded-xl bg-brand-600 px-4 py-3 text-sm font-semibold text-white">
                      Add Customer
                    </button>
                  </div>
                </div>
                <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
                  <select {...register('clientId', { required: true })} className="rounded-2xl border border-slate-200 px-4 py-3">
                    <option value="">Select customer</option>
                    {customers.map((customer) => (
                      <option key={customer.clientId || customer.ClientId} value={customer.clientId || customer.ClientId}>
                        {customer.customerName || customer.CustomerName}
                      </option>
                    ))}
                  </select>
                  <input {...register('address')} placeholder="Address" className="rounded-2xl border border-slate-200 px-4 py-3" />
                  <input {...register('city')} placeholder="City" className="rounded-2xl border border-slate-200 px-4 py-3" />
                  <input {...register('phone')} placeholder="Phone" className="rounded-2xl border border-slate-200 px-4 py-3" />
                </div>
              </div>
            ) : (
              <div className="mt-6 space-y-4">
                <div>
                  <h3 className="text-lg font-semibold text-slate-900">Dynamic Item Grid</h3>
                  <p className="mt-1 text-sm text-slate-500">Create a new item or pick an existing one by typing a code or searching the list.</p>
                </div>

                <div className="grid gap-4 rounded-2xl border border-slate-200 bg-slate-50 p-4 md:grid-cols-2 xl:grid-cols-4">
                  <input value={itemDraft.itemCode} onChange={(event) => handleItemDraftChange('itemCode', event.target.value)} placeholder="Item code" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <input value={itemDraft.description} onChange={(event) => handleItemDraftChange('description', event.target.value)} placeholder="Description" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <input value={itemDraft.price} onChange={(event) => handleItemDraftChange('price', event.target.value)} placeholder="Price" type="number" min="0" step="0.01" className="rounded-2xl border border-slate-200 px-4 py-3" required />
                  <div className="flex items-end justify-end">
                    <button type="button" onClick={handleCreateItem} className="rounded-xl bg-brand-600 px-4 py-3 text-sm font-semibold text-white">
                      Add Item
                    </button>
                  </div>
                </div>

                <div className="overflow-x-auto rounded-2xl border border-slate-200">
                  <table className="min-w-full divide-y divide-slate-200">
                    <thead className="bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
                      <tr>
                        <th className="px-4 py-3">Item Code</th>
                        <th className="px-4 py-3">Description</th>
                        <th className="px-4 py-3">Price</th>
                        <th className="px-4 py-3">Quantity</th>
                        <th className="px-4 py-3">Tax Rate</th>
                        <th className="px-4 py-3">Excl.</th>
                        <th className="px-4 py-3">Tax</th>
                        <th className="px-4 py-3">Incl.</th>
                        <th className="px-4 py-3">Note</th>
                        <th className="px-4 py-3">Action</th>
                      </tr>
                    </thead>
                    <tbody className="divide-y divide-slate-100 bg-white">
                      {resolvedTotals.enriched.map((line, index) => {
                        const selectedItem = itemOptions.find((entry) => String(entry.itemId) === String(line.itemId))
                        const query = itemQueries[index] ?? ''
                        const filteredOptions = itemOptions.filter((entry) => {
                          const searchText = query.trim().toLowerCase()
                          if (!searchText) return true
                          return entry.itemCode.toLowerCase().includes(searchText) || entry.description.toLowerCase().includes(searchText)
                        })

                        return (
                          <tr key={index}>
                            <td className="px-4 py-3 align-top">
                              <input
                                list={`item-options-${index}`}
                                value={query}
                                onChange={(event) => handleItemQueryChange(index, event.target.value)}
                                placeholder="Type item code or description"
                                className="w-48 rounded-xl border border-slate-200 px-3 py-2 text-sm"
                              />
                              <datalist id={`item-options-${index}`}>
                                {itemOptions.map((entry) => <option key={entry.itemId} value={entry.label} />)}
                              </datalist>
                              <select
                                value={selectedItem ? selectedItem.itemId : ''}
                                onChange={(event) => syncItemSelection(index, event.target.value)}
                                className="mt-2 w-48 rounded-xl border border-slate-200 px-3 py-2 text-sm"
                              >
                                <option value="">Select item</option>
                                {filteredOptions.map((entry) => (
                                  <option key={entry.itemId} value={entry.itemId}>
                                    {entry.label}
                                  </option>
                                ))}
                              </select>
                            </td>
                            <td className="px-4 py-3">{selectedItem ? selectedItem.description : '-'}</td>
                            <td className="px-4 py-3 text-sm text-slate-700">{line.price.toFixed(2)}</td>
                            <td className="px-4 py-3"><input type="number" min="1" value={line.quantity} onChange={(event) => updateLine(index, 'quantity', event.target.value)} className="w-24 rounded-xl border border-slate-200 px-3 py-2 text-sm" /></td>
                            <td className="px-4 py-3"><input type="number" min="0" value={line.taxRate} onChange={(event) => updateLine(index, 'taxRate', event.target.value)} className="w-24 rounded-xl border border-slate-200 px-3 py-2 text-sm" /></td>
                            <td className="px-4 py-3 text-sm">{line.exclAmount.toFixed(2)}</td>
                            <td className="px-4 py-3 text-sm">{line.taxAmount.toFixed(2)}</td>
                            <td className="px-4 py-3 text-sm font-semibold text-brand-700">{line.inclAmount.toFixed(2)}</td>
                            <td className="px-4 py-3"><input value={line.note} onChange={(event) => updateLine(index, 'note', event.target.value)} className="w-48 rounded-xl border border-slate-200 px-3 py-2 text-sm" /></td>
                            <td className="px-4 py-3">
                              <button type="button" onClick={() => removeLine(index)} className="inline-flex items-center gap-2 rounded-xl border border-rose-200 px-3 py-2 text-sm font-medium text-rose-600 disabled:opacity-50" disabled={lines.length === 1}>
                                <FaTrash /> Remove
                              </button>
                            </td>
                          </tr>
                        )
                      })}
                    </tbody>
                  </table>
                </div>
              </div>
            )}
          </section>

          <section className="rounded-3xl bg-white p-6 shadow-soft">
            <div className="flex justify-end">
              <div className="grid gap-2 text-right">
                <div className="flex items-center gap-4 justify-end"><span className="w-28 text-slate-500">Sub Total</span><span className="w-48 rounded-xl border border-slate-200 bg-slate-50 px-4 py-2 text-right font-medium">{resolvedTotals.subTotal.toFixed(2)}</span></div>
                <div className="flex items-center gap-4 justify-end"><span className="w-28 text-slate-500">Tax Total</span><span className="w-48 rounded-xl border border-slate-200 bg-slate-50 px-4 py-2 text-right font-medium">{resolvedTotals.taxTotal.toFixed(2)}</span></div>
                <div className="flex items-center gap-4 justify-end"><span className="w-28 text-slate-500">Grand Total</span><span className="w-48 rounded-xl border border-slate-200 bg-brand-50 px-4 py-2 text-right font-semibold text-brand-700">{resolvedTotals.grandTotal.toFixed(2)}</span></div>
              </div>
            </div>
          </section>

          <section className="flex justify-end gap-3">
            <button type="button" onClick={() => navigate('/')} className="rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700">
              <FaTimes /> Cancel
            </button>
            <button type="button" onClick={() => window.print()} className="rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700">
              <FaPrint /> Print
            </button>
            <button type="submit" className="rounded-xl bg-brand-600 px-4 py-2 text-sm font-semibold text-white">
              <FaSave /> {mode === 'edit' ? 'Update' : 'Save'}
            </button>
          </section>
        </form>
      )}
    </div>
  )
}
