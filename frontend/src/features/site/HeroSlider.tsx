import { ChevronLeft, ChevronRight, Pause, Play } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { mediaUrl } from '../../api/client'
import type { ContentItem } from '../../api/types'
import { SmartLink } from '../../components/site/SmartLink'
import { useLocalized } from '../../lib/useLocalized'

const reducedMotion = () => typeof window !== 'undefined' && window.matchMedia?.('(prefers-reduced-motion: reduce)').matches

/** Full-width banner slider (section "home.hero"). Auto-advances every 7 s unless paused, hovered, or reduced motion is on. */
export function HeroSlider({ slides }: { slides: ContentItem[] }) {
  const { t } = useTranslation()
  const { pick } = useLocalized()
  const [index, setIndex] = useState(0)
  const [paused, setPaused] = useState(reducedMotion)
  const [hover, setHover] = useState(false)
  const count = slides.length

  useEffect(() => {
    if (paused || hover || count < 2) return
    const timer = window.setTimeout(() => setIndex(i => (i + 1) % count), 7000)
    return () => window.clearTimeout(timer)
  }, [index, paused, hover, count])

  if (count === 0) return null
  const go = (i: number) => setIndex((i + count) % count)

  return (
    <section aria-roledescription="carousel" aria-label="Pharmaplast" className="relative h-[calc(100svh-var(--header-h,4rem))] min-h-[28rem] w-full overflow-hidden bg-brand-900"
      onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)} onFocus={() => setHover(true)} onBlur={() => setHover(false)}>
      {slides.map((s, i) => {
        const title = pick(s.title, s.arTitle)
        const subtitle = pick(s.subtitle, s.arSubtitle)
        return (
          <div key={s.id} role="group" aria-roledescription="slide" aria-label={`${i + 1} / ${count}`} aria-hidden={i !== index}
            className={`absolute inset-0 transition-opacity duration-700 ${i === index ? 'opacity-100' : 'pointer-events-none opacity-0'}`}>
            {s.imageUrl && <img src={mediaUrl(s.imageUrl)} alt="" className="absolute inset-0 size-full object-cover" fetchPriority={i === 0 ? 'high' : 'low'} />}
            {(title || subtitle) && <div className="absolute inset-0 bg-gradient-to-r from-brand-900/85 via-brand-900/45 to-transparent rtl:bg-gradient-to-l" />}
            <div className="relative mx-auto flex h-full max-w-7xl items-center px-4 sm:px-6">
              <div className="max-w-2xl text-white">
                {title && <p className="text-sm font-semibold tracking-[0.2em] text-mint-50 uppercase">{title}</p>}
                {subtitle && <h1 className="mt-4 text-4xl leading-tight font-bold sm:text-5xl lg:text-6xl">{subtitle}</h1>}
                {s.linkUrl && (
                  <SmartLink to={s.linkUrl} className="mt-9 inline-flex rounded-lg bg-white px-7 py-3.5 text-sm font-semibold text-brand-800 shadow hover:bg-brand-50">
                    {pick(s.linkText, s.arLinkText) || t('site.readMore')}
                  </SmartLink>
                )}
              </div>
            </div>
          </div>
        )
      })}

      {count > 1 && (
        <div className="absolute inset-x-0 bottom-6 flex items-center justify-center gap-3">
          <button type="button" onClick={() => go(index - 1)} aria-label={t('site.prevSlide')} className="rounded-full bg-white/20 p-2 text-white backdrop-blur hover:bg-white/35"><ChevronLeft className="size-5 rtl:rotate-180" /></button>
          {slides.map((s, i) => (
            <button key={s.id} type="button" onClick={() => go(i)} aria-label={t('site.goToSlide', { n: i + 1 })} aria-current={i === index}
              className={`h-2 rounded-full transition-all ${i === index ? 'w-8 bg-white' : 'w-2 bg-white/50 hover:bg-white/80'}`} />
          ))}
          <button type="button" onClick={() => go(index + 1)} aria-label={t('site.nextSlide')} className="rounded-full bg-white/20 p-2 text-white backdrop-blur hover:bg-white/35"><ChevronRight className="size-5 rtl:rotate-180" /></button>
          <button type="button" onClick={() => setPaused(p => !p)} aria-label={paused ? t('site.play') : t('site.pause')} className="rounded-full bg-white/20 p-2 text-white backdrop-blur hover:bg-white/35">
            {paused ? <Play className="size-4" /> : <Pause className="size-4" />}
          </button>
        </div>
      )}
    </section>
  )
}
