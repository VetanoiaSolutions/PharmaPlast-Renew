import type { ReactNode } from 'react'

export function SectionHeading({ eyebrow, title, text, center, action }: { eyebrow?: string; title: string; text?: string | null; center?: boolean; action?: ReactNode }) {
  return (
    <div className={`flex flex-wrap items-end justify-between gap-4 ${center ? 'flex-col items-center text-center' : ''}`}>
      <div className={center ? 'max-w-2xl' : 'max-w-3xl'}>
        {eyebrow && <p className="text-sm font-semibold tracking-wide text-mint-500 uppercase">{eyebrow}</p>}
        <h2 className="mt-2 text-3xl font-bold text-brand-900 sm:text-4xl">{title}</h2>
        {text && <p className="mt-3 text-gray-600">{text}</p>}
      </div>
      {action}
    </div>
  )
}
