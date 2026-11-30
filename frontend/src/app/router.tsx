import { createBrowserRouter, Navigate, useParams } from 'react-router'
import { PublicLayout } from '../components/layout/PublicLayout'
import { Spinner } from '../components/ui/States'
import { initialLanguage } from '../config/languages'
import { AboutPage } from '../features/about/AboutPage'
import { CatalogPage } from '../features/catalog/CatalogPage'
import { ProductPage } from '../features/catalog/ProductPage'
import { ContactPage } from '../features/contact/ContactPage'
import { HomePage } from '../features/home/HomePage'
import { NotFoundPage } from '../features/NotFoundPage'
import { QuotePage } from '../features/quote/QuotePage'
import { CareersPage } from '../features/site/CareersPage'
import { PostPage } from '../features/site/PostPage'
import { PostsPage } from '../features/site/PostsPage'

/** Old WordPress URLs (/product/x/, /product-category/a/b/) keep working: they redirect to the English pages. */
function LegacyProduct() { return <Navigate to={`/en/product/${useParams().slug}`} replace /> }
function LegacyCategory() {
  const parts = (useParams()['*'] ?? '').split('/').filter(Boolean)
  return <Navigate to={parts.length ? `/en/category/${parts[parts.length - 1]}` : '/en/products'} replace />
}

/** "/" opens the saved language, else the browser's language, else English. */
function RootRedirect() { return <Navigate to={`/${initialLanguage()}`} replace /> }

// The admin is a separate chunk: public visitors never download it.
const admin = () => import('../features/admin')

export const router = createBrowserRouter([
  { path: '/', element: <RootRedirect /> },
  { path: '/product/:slug', element: <LegacyProduct /> },
  { path: '/product-category/*', element: <LegacyCategory /> },
  { path: '/shop', element: <Navigate to="/en/products" replace /> },
  { path: '/request-quote', element: <Navigate to="/en/quote" replace /> },
  { path: '/about-us', element: <Navigate to="/en/about" replace /> },
  { path: '/contact-us', element: <Navigate to="/en/contact" replace /> },
  { path: '/careers', element: <Navigate to="/en/careers" replace /> },
  { path: '/blogs', element: <Navigate to="/en/blog" replace /> },
  { path: '/blog', element: <Navigate to="/en/blog" replace /> },
  { path: '/events', element: <Navigate to="/en/events" replace /> },
  { path: '/admin/login', lazy: async () => ({ Component: (await admin()).LoginPage }), hydrateFallbackElement: <Spinner /> },
  {
    path: '/admin',
    lazy: async () => ({ Component: (await admin()).AdminLayout }),
    hydrateFallbackElement: <Spinner />,
    children: [
      { index: true, lazy: async () => ({ Component: (await admin()).DashboardPage }) },
      { path: 'products', lazy: async () => ({ Component: (await admin()).ProductsPage }) },
      { path: 'products/:id', lazy: async () => ({ Component: (await admin()).ProductEditPage }) },
      { path: 'categories', lazy: async () => ({ Component: (await admin()).CategoriesPage }) },
      { path: 'content', lazy: async () => ({ Component: (await admin()).SiteContentPage }) },
      { path: 'posts', lazy: async () => ({ Component: (await admin()).PostsAdminPage }) },
      { path: 'posts/:id', lazy: async () => ({ Component: (await admin()).PostEditPage }) },
      { path: 'media', lazy: async () => ({ Component: (await admin()).MediaPage }) },
      { path: 'quotes', lazy: async () => ({ Component: (await admin()).QuotesPage }) },
      { path: 'quotes/:id', lazy: async () => ({ Component: (await admin()).QuoteDetailPage }) },
      { path: 'messages', lazy: async () => ({ Component: (await admin()).MessagesPage }) },
    ],
  },
  {
    path: '/:lang',
    element: <PublicLayout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: 'products', element: <CatalogPage /> },
      { path: 'category/:slug', element: <CatalogPage /> },
      { path: 'product/:slug', element: <ProductPage /> },
      { path: 'quote', element: <QuotePage /> },
      { path: 'contact', element: <ContactPage /> },
      { path: 'about', element: <AboutPage /> },
      { path: 'careers', element: <CareersPage /> },
      { path: 'blog', element: <PostsPage key="blog" kind="Blog" /> },
      { path: 'events', element: <PostsPage key="events" kind="Event" /> },
      { path: 'news/:slug', element: <PostPage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])
