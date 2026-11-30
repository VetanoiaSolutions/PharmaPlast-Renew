import { useState } from 'react'

type Errors<T> = Partial<Record<keyof T, string>>

/** Minimal controlled-form helper: values, per-field errors, and a bind() for inputs. */
export function useForm<T extends Record<string, string>>(initial: T, validate: (v: T) => Errors<T>) {
  const [values, setValues] = useState(initial)
  const [errors, setErrors] = useState<Errors<T>>({})

  return {
    values,
    errors,
    reset: () => { setValues(initial); setErrors({}) },
    bind: (name: keyof T) => ({
      name: String(name),
      value: values[name],
      onChange: (e: { target: { value: string } }) => {
        setValues(v => ({ ...v, [name]: e.target.value }))
        if (errors[name]) setErrors(er => ({ ...er, [name]: undefined }))
      },
      error: errors[name] ?? null,
    }),
    /** Returns true when valid; otherwise shows the errors and focuses the first invalid field. */
    check: () => {
      const found = validate(values)
      setErrors(found)
      const first = Object.keys(found).find(k => found[k as keyof T])
      if (first) document.querySelector<HTMLElement>(`[name="${first}"]`)?.focus()
      return !first
    },
  }
}

export const isEmail = (v: string) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(v.trim())
