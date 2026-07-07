import { Outlet } from 'react-router-dom'
import { Link, NavLink } from 'react-router-dom'
import { FaClipboardList, FaFileInvoiceDollar, FaHome } from 'react-icons/fa'

const navItems = [
  { to: '/', label: 'Orders', icon: FaHome },
  { to: '/orders/new', label: 'New Order', icon: FaFileInvoiceDollar },
  { to: '/reference', label: 'Reference Data', icon: FaClipboardList }
]

export default function AppLayout() {
  return (
    <div className="min-h-screen text-slate-900 lg:flex">
      <aside className="ui-topbar no-print w-full px-6 py-5 lg:w-72 lg:border-b-0 lg:border-r">
        <Link to="/" className="block">
          <div className="text-xs font-semibold uppercase tracking-[0.35em] text-brand-700">Enterprise ERP</div>
          <h1 className="mt-2 text-2xl font-bold text-slate-950">Sales Orders</h1>
        </Link>
        <nav className="mt-8 space-y-2">
          {navItems.map(({ to, label, icon: Icon }) => (
            <NavLink
              key={to}
              to={to}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-2xl px-4 py-3 text-sm font-medium transition ${isActive ? 'bg-brand-50 text-brand-700' : 'text-slate-600 hover:bg-slate-100'}`
              }
            >
              <Icon />
              {label}
            </NavLink>
          ))}
        </nav>
      </aside>
      <div className="flex-1">
        <header className="ui-topbar no-print px-6 py-4">
          <div className="flex items-center justify-between">
            <div>
              <div className="text-sm text-slate-500">Sales Order Management System</div>
              <div className="text-lg font-semibold text-slate-900">Professional ERP Dashboard</div>
            </div>
          </div>
        </header>
        <main className="mx-auto max-w-7xl p-4 sm:p-6 lg:p-8">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
