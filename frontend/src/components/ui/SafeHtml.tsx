import DOMPurify from 'dompurify'
import { useMemo } from 'react'
import { mediaUrl } from '../../api/client'

// Links to /uploads/... must follow the API origin when it differs from the site's.
DOMPurify.addHook('afterSanitizeAttributes', node => {
  for (const attr of ['src', 'href']) {
    const value = node.getAttribute(attr)
    if (value?.startsWith('/uploads/')) node.setAttribute(attr, mediaUrl(value)!)
  }
  // External links and uploaded files (certificates, catalogues) open in a new tab.
  const href = node.tagName === 'A' ? node.getAttribute('href') ?? '' : ''
  if (href.startsWith('http') || href.includes('/uploads/')) {
    node.setAttribute('target', '_blank')
    node.setAttribute('rel', 'noopener noreferrer')
  }
  if (node.tagName === 'IMG') node.setAttribute('loading', 'lazy')
})

/** Renders stored HTML after removing scripts, event handlers, iframes and inline styles. */
export function SafeHtml({ html, className = '' }: { html: string; className?: string }) {
  const clean = useMemo(
    () => DOMPurify.sanitize(html, { FORBID_TAGS: ['style', 'iframe', 'form', 'input'], FORBID_ATTR: ['style'], ADD_ATTR: ['target'] }),
    [html],
  )
  return <div className={`rich-text ${className}`} dangerouslySetInnerHTML={{ __html: clean }} />
}
