import { ClipboardList, ExternalLink, FileText, FolderTree, Image, LayoutDashboard, LayoutTemplate, LogOut, Mail, Package } from 'lucide-react'
import { useEffect, type ReactNode } from 'react'
import { NavLink, Outlet, useLocation, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { RequireAdmin, useAdminSession } from './auth'

const nav = [
  { to: '/admin', label: 'Dashboard', icon: LayoutDashboard, end: true },
  { to: '/admin/products', label: 'Products', icon: Package },
  { to: '/admin/categories', label: 'Categories', icon: FolderTree },
  { to: '/admin/content', label: 'Site content', icon: LayoutTemplate },
  { to: '/admin/posts', label: 'Blog & events', icon: FileText },
  { to: '/admin/media', label: 'Media', icon: Image },
  { to: '/admin/quotes', label: 'Quote requests', icon: ClipboardList },
  { to: '/admin/messages', label: 'Messages', icon: Mail },
]

/** The admin is in English (LTR). Arabic content is edited in the "Arabic" fields. */
export function AdminLayout() {
  const { session, signOut } = useAdminSession()
  const navigate = useNavigate()
  const { pathname } = useLocation()
  const { i18n } = useTranslation()
  useEffect(() => {
    void i18n.changeLanguage('en')
    document.documentElement.lang = 'en'
    document.documentElement.dir = 'ltr'
    document.title = 'Admin | Pharmaplast'
  }, [i18n])

  return (
    <RequireAdmin session={session}>
      <div className="flex min-h-screen bg-gray-50">
        <aside className="sticky top-0 hidden h-screen w-60 shrink-0 flex-col border-e border-gray-200 bg-white md:flex">
          <div className="border-b border-gray-100 p-4"><img src="/logo.png" alt="Pharmaplast" className="h-9 w-auto" /></div>
          <nav className="flex-1 space-y-1 p-3">
            {nav.map(n => (
              <NavLink key={n.to} to={n.to} end={n.end} className={({ isActive }) => `flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium ${isActive ? 'bg-brand-50 text-brand-700' : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'}`}>
                <n.icon className="size-4" aria-hidden />{n.label}
              </NavLink>
            ))}
          </nav>
          <a href="/en" target="_blank" rel="noreferrer" className="mx-3 mb-2 flex items-center gap-2 rounded-lg px-3 py-2 text-sm text-gray-500 hover:bg-gray-50"><ExternalLink className="size-4" />View site</a>
        </aside>

        <div className="flex min-w-0 flex-1 flex-col">
          <header className="flex h-14 items-center justify-between border-b border-gray-200 bg-white px-4 sm:px-6">
            <select className="rounded-lg border-0 py-1.5 text-sm ring-1 ring-gray-200 md:hidden" aria-label="Section" onChange={e => navigate(e.target.value)} value={pathname}>
              {nav.map(n => <option key={n.to} value={n.to}>{n.label}</option>)}
            </select>
            <span className="hidden text-sm text-gray-500 md:block">Pharmaplast admin</span>
            <div className="flex items-center gap-3 text-sm">
              <span className="hidden text-gray-700 sm:inline">{session?.fullName}</span>
              <button type="button" onClick={() => { signOut(); navigate('/admin/login') }} className="inline-flex items-center gap-1.5 rounded-lg px-2.5 py-1.5 text-gray-600 hover:bg-gray-100"><LogOut className="size-4" />Sign out</button>
            </div>
          </header>
          <main className="min-w-0 flex-1 p-4 sm:p-6 lg:p-8"><Outlet /></main>
        </div>
      </div>
    </RequireAdmin>
  )
}

export function PageHeader({ title, actions, children }: { title: string; actions?: ReactNode; children?: ReactNode }) {
  return (
    <div className="mb-6 flex flex-wrap items-start justify-between gap-4">
      <div><h1 className="text-2xl font-bold text-gray-900">{title}</h1>{children}</div>
      {actions && <div className="flex flex-wrap gap-2">{actions}</div>}
    </div>
  )
}
