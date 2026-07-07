export default function LoadingOverlay({ active }) {
  if (!active) return null

  return (
    <div className="fixed inset-0 z-40 flex items-center justify-center bg-white/70 backdrop-blur-sm">
      <div className="rounded-2xl bg-white px-6 py-4 text-sm font-medium text-slate-700 shadow-soft">Loading...</div>
    </div>
  )
}
