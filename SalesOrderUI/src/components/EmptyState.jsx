export default function EmptyState({ title, subtitle, action }) {
  return (
    <div className="rounded-3xl border border-dashed border-slate-200 bg-white p-10 text-center shadow-soft">
      <h3 className="text-lg font-semibold text-slate-900">{title}</h3>
      <p className="mt-2 text-sm text-slate-500">{subtitle}</p>
      {action ? <div className="mt-6">{action}</div> : null}
    </div>
  )
}
