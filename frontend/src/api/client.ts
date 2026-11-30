import type { ApiResult } from './types'
import { readJson, writeJson } from '../lib/storage'

const BASE = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/$/, '')

/** Image/file URLs from the API are relative ("/uploads/..."). Prefix them when the API lives on another origin. */
export const mediaUrl = (url: string | null | undefined) => (url && url.startsWith('/uploads/') ? BASE + url : url ?? undefined)

export class ApiError extends Error {
  constructor(public status: number, public messages: string[]) {
    super(messages[0] ?? `Request failed (${status})`)
  }
}

// ── Admin session (sessionStorage: ends when the browser tab closes) ──────────
const SESSION_KEY = 'pp.admin'
export interface AdminSession { token: string; fullName: string; expiresAtUtc: string }
export const getSession = (): AdminSession | null => {
  const s = readJson<AdminSession | null>('session', SESSION_KEY, null)
  return s && new Date(s.expiresAtUtc).getTime() > Date.now() ? s : null
}
export const setSession = (s: AdminSession | null) => writeJson('session', SESSION_KEY, s)

type Method = 'GET' | 'POST' | 'PUT' | 'DELETE'

export async function request<T>(method: Method, url: string, body?: unknown): Promise<ApiResult<T>> {
  const headers: Record<string, string> = { Accept: 'application/json' }
  const session = getSession()
  if (session) headers.Authorization = `Bearer ${session.token}`
  const isForm = body instanceof FormData
  if (body !== undefined && !isForm) headers['Content-Type'] = 'application/json'

  let res: Response
  try {
    res = await fetch(BASE + url, { method, headers, body: body === undefined ? undefined : isForm ? body : JSON.stringify(body) })
  } catch {
    throw new ApiError(0, ['Cannot reach the server. Check your connection.'])
  }

  if (res.status === 401 && url.startsWith('/api/') && !url.startsWith('/api/Authentication')) {
    setSession(null)
    window.dispatchEvent(new Event('pp:unauthorized'))
  }

  let json: ApiResult<T> | null = null
  try {
    json = (await res.json()) as ApiResult<T>
  } catch {
    /* empty or non-JSON body */
  }

  if (!res.ok || !json || json.isSuccess === false) {
    const messages = json?.errorMessages?.length ? json.errorMessages : [statusMessage(res.status)]
    throw new ApiError(res.status, messages)
  }
  return json
}

function statusMessage(status: number) {
  if (status === 429) return 'Too many attempts. Please wait a minute and try again.'
  if (status === 403) return 'You do not have permission to do this.'
  if (status === 404) return 'Not found.'
  return 'Something went wrong. Please try again.'
}

export const qs = (params: Record<string, string | number | boolean | null | undefined>) => {
  const p = new URLSearchParams()
  for (const [k, v] of Object.entries(params)) if (v !== undefined && v !== null && v !== '') p.set(k, String(v))
  const s = p.toString()
  return s ? `?${s}` : ''
}
