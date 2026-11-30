import { mediaUrl } from '../../api/client'

/** YouTube (privacy-enhanced) / Vimeo embed, or a video file uploaded to /uploads. Anything else renders nothing. */
export function Video({ url, title, className = '' }: { url: string; title: string; className?: string }) {
  const youtube = url.match(/(?:youtube\.com\/(?:watch\?v=|embed\/|shorts\/)|youtu\.be\/)([\w-]{6,})/)
  const vimeo = url.match(/vimeo\.com\/(?:video\/)?(\d+)/)
  const box = `relative aspect-video overflow-hidden rounded-2xl bg-gray-900 ${className}`

  if (youtube || vimeo) {
    const src = youtube ? `https://www.youtube-nocookie.com/embed/${youtube[1]}?rel=0` : `https://player.vimeo.com/video/${vimeo![1]}`
    return (
      <div className={box}>
        <iframe src={src} title={title} loading="lazy" allow="accelerometer; encrypted-media; gyroscope; picture-in-picture; fullscreen"
          referrerPolicy="strict-origin-when-cross-origin" allowFullScreen className="absolute inset-0 size-full" />
      </div>
    )
  }
  if (url.startsWith('/uploads/') && /\.(mp4|webm)$/i.test(url))
    return <div className={box}><video src={mediaUrl(url)} controls preload="metadata" className="absolute inset-0 size-full object-cover" aria-label={title} /></div>
  return null
}
