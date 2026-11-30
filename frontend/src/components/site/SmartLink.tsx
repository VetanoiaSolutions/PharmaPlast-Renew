import type { ReactNode } from 'react'
import { Link } from 'react-router'
import { mediaUrl } from '../../api/client'
import { useLocalized } from '../../lib/useLocalized'

/**
 * Links stored by editors: "/product/x" becomes "/en/product/x" (current language);
 * files under /uploads and external https links open in a new tab; mailto:/tel: open normally.
 */
export function SmartLink({ to, className, children, ariaLabel }: { to: string; className?: string; children: ReactNode; ariaLabel?: string }) {
  const { path } = useLocalized()
  if (to.startsWith('/') && !to.startsWith('/uploads/') && !to.startsWith('//'))
    return <Link to={path(to)} className={className} aria-label={ariaLabel}>{children}</Link>
  const href = to.startsWith('/uploads/') ? mediaUrl(to)! : to
  const newTab = !/^(mailto|tel):/i.test(href)
  return <a href={href} className={className} aria-label={ariaLabel} {...(newTab ? { target: '_blank', rel: 'noopener noreferrer' } : {})}>{children}</a>
}
