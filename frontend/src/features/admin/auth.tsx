import { useEffect, useState, type ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router'
import { getSession, setSession, type AdminSession } from '../../api/client'

export function useAdminSession() {
  const [session, setState] = useState<AdminSession | null>(getSession)
  useEffect(() => {
    const onExpired = () => setState(null)
    window.addEventListener('pp:unauthorized', onExpired)
    return () => window.removeEventListener('pp:unauthorized', onExpired)
  }, [])
  return {
    session,
    signIn: (s: AdminSession) => { setSession(s); setState(s) },
    signOut: () => { setSession(null); setState(null) },
  }
}

/** Sends visitors without a valid admin session to the login page (the API also refuses them: this is only UX). */
export function RequireAdmin({ session, children }: { session: AdminSession | null; children: ReactNode }) {
  const location = useLocation()
  if (!session) return <Navigate to="/admin/login" replace state={{ from: location.pathname }} />
  return children
}
