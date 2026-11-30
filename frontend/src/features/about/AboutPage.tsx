import { useTranslation } from 'react-i18next'
import { mediaUrl } from '../../api/client'
import { CallToAction } from '../../components/site/CallToAction'
import { Video } from '../../components/site/Video'
import { SafeHtml } from '../../components/ui/SafeHtml'
import { Skeleton } from '../../components/ui/States'
import { useContent } from '../../lib/useContent'
import { useLocalized } from '../../lib/useLocalized'
import { usePageTitle } from '../../lib/usePageTitle'

/** About page: "about.intro" (one item) + "about.sections" (alternating text / image or video blocks). */
export function AboutPage() {
  const { t } = useTranslation()
  const { pick, isAr } = useLocalized()
  usePageTitle(t('about.title'))
  const content = useContent('about')
  const intro = content.first('about.intro')
  const sections = content.items('about.sections')
  const ltrIfEnglishOnly = (ar: string | null) => (isAr && !ar ? 'ltr' : undefined)

  return (
    <>
      <section className="bg-gradient-to-br from-brand-50 via-white to-mint-50">
        <div className="mx-auto grid max-w-7xl items-center gap-10 px-4 py-16 sm:px-6 lg:grid-cols-2 lg:py-24">
          <div>
            <p className="text-sm font-semibold tracking-wide text-mint-500 uppercase">{t('about.title')}</p>
            {content.isPending ? <Skeleton className="mt-4 h-24" /> : (
              <>
                <h1 className="mt-3 text-3xl font-bold text-brand-900 sm:text-4xl">{pick(intro?.title, intro?.arTitle) || t('about.lead')}</h1>
                {intro?.subtitle && <p className="mt-4 text-xl text-brand-700">{pick(intro.subtitle, intro.arSubtitle)}</p>}
                {intro?.body ? <div dir={ltrIfEnglishOnly(intro.arBody)}><SafeHtml html={pick(intro.body, intro.arBody)} className="mt-5 text-lg" /></div>
                  : !intro && <p className="mt-5 text-lg text-gray-600">{t('about.body')}</p>}
              </>
            )}
          </div>
          {intro?.videoUrl ? <Video url={intro.videoUrl} title={t('about.title')} className="shadow-xl" />
            : intro?.imageUrl ? <img src={mediaUrl(intro.imageUrl)} alt="" className="w-full rounded-2xl shadow-xl" /> : null}
        </div>
      </section>

      <div className="mx-auto max-w-7xl space-y-20 px-4 py-20 sm:px-6">
        {sections.map((s, i) => {
          const title = pick(s.title, s.arTitle)
          const media = s.videoUrl ? <Video url={s.videoUrl} title={title} />
            : s.imageUrl ? <img src={mediaUrl(s.imageUrl)} alt={title} loading="lazy" className="w-full rounded-2xl bg-gray-50 object-contain ring-1 ring-gray-100" /> : null
          return (
            <section key={s.id} className={`grid items-start gap-10 ${media ? 'lg:grid-cols-2 lg:gap-16' : 'max-w-4xl'}`}>
              <div className={media && i % 2 === 1 ? 'lg:order-2' : ''}>
                {title && <h2 className="text-2xl font-bold text-brand-900 sm:text-3xl">{title}</h2>}
                {s.body && <div dir={ltrIfEnglishOnly(s.arBody)}><SafeHtml html={pick(s.body, s.arBody)} className="mt-5" /></div>}
              </div>
              {media}
            </section>
          )
        })}
      </div>
      <CallToAction />
    </>
  )
}
