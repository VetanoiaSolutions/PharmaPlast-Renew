import { useMutation } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router'
import { adminApi } from '../../api/admin'
import { ApiError } from '../../api/client'
import { Button } from '../../components/ui/Button'
import { TextField } from '../../components/ui/Field'
import { useAdminSession } from './auth'

export function LoginPage() {
  const { session, signIn } = useAdminSession()
  const navigate = useNavigate()
  const from = (useLocation().state as { from?: string } | null)?.from ?? '/admin'
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  useEffect(() => { document.documentElement.dir = 'ltr'; document.title = 'Sign in | Pharmaplast admin' }, [])

  const login = useMutation({
    mutationFn: () => adminApi.login(email.trim(), password),
    onSuccess: res => {
      const d = res.data
      signIn({ token: d.token, fullName: d.fullName.trim() || d.userName, expiresAtUtc: d.expiresAtUtc })
      navigate(from, { replace: true })
    },
  })
  if (session) return <Navigate to={from} replace />

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-br from-brand-50 to-white px-4">
      <form className="w-full max-w-sm space-y-5 rounded-2xl bg-white p-8 shadow-xl ring-1 ring-gray-100" onSubmit={e => { e.preventDefault(); login.mutate() }}>
        <img src="/logo.png" alt="Pharmaplast" className="mx-auto h-12 w-auto" />
        <h1 className="text-center text-lg font-semibold text-gray-900">Sign in to the admin</h1>
        <TextField label="Email or username" autoComplete="username" required value={email} onChange={e => setEmail(e.target.value)} />
        <TextField label="Password" type="password" autoComplete="current-password" required value={password} onChange={e => setPassword(e.target.value)} />
        {login.error && (
          <p role="alert" className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-700">
            {login.error instanceof ApiError ? login.error.message : 'Sign-in failed'}
          </p>
        )}
        <Button type="submit" className="w-full py-3" disabled={login.isPending || !email || !password}>{login.isPending ? 'Signing in…' : 'Sign in'}</Button>
      </form>
    </div>
  )
}
