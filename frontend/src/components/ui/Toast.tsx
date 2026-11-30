import { CheckCircle2, XCircle } from 'lucide-react'
import { createContext, useCallback, useContext, useState, type ReactNode } from 'react'

type Toast = { id: number; kind: 'success' | 'error'; text: string }
const Ctx = createContext<(kind: Toast['kind'], text: string) => void>(() => {})

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([])
  const push = useCallback((kind: Toast['kind'], text: string) => {
    const id = Date.now() + Math.random()
    setToasts(t => [...t, { id, kind, text }])
    setTimeout(() => setToasts(t => t.filter(x => x.id !== id)), kind === 'error' ? 7000 : 3500)
  }, [])
  return (
    <Ctx.Provider value={push}>
      {children}
      <div aria-live="polite" className="fixed end-4 bottom-4 z-[60] flex w-80 flex-col gap-2">
        {toasts.map(t => (
          <div key={t.id} role={t.kind === 'error' ? 'alert' : 'status'} className={`flex items-start gap-2 rounded-xl px-4 py-3 text-sm shadow-lg ring-1 ${t.kind === 'success' ? 'bg-white text-gray-800 ring-mint-500/30' : 'bg-red-50 text-red-800 ring-red-200'}`}>
            {t.kind === 'success' ? <CheckCircle2 className="mt-0.5 size-4 shrink-0 text-mint-500" /> : <XCircle className="mt-0.5 size-4 shrink-0 text-red-500" />}
            {t.text}
          </div>
        ))}
      </div>
    </Ctx.Provider>
  )
}

export const useToast = () => useContext(Ctx)
