import { Link } from 'react-router-dom'

export default function NotFoundPage() {
  return (
    <div className="rounded-3xl bg-white p-12 text-center shadow-soft">
      <div className="text-sm font-semibold uppercase tracking-[0.3em] text-brand-700">404</div>
      <h2 className="mt-3 text-3xl font-bold text-slate-900">Page not found</h2>
      <p className="mt-2 text-slate-500">The requested page does not exist.</p>
      <Link to="/" className="mt-6 inline-flex rounded-xl bg-brand-600 px-5 py-3 text-sm font-semibold text-white">
        Go to Orders
      </Link>
    </div>
  )
}
