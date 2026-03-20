import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { apiPost } from '../api/client'
import { useAuth } from '../hooks/useAuth'

export function LoginPage() {
  const [emailOrUserName, setEmailOrUserName] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError('')
    try {
      const r = await apiPost<{ userId: string; token: string; userName: string }>('/auth/login', { emailOrUserName, password })
      login(r.token, r.userId, r.userName)

      try {
        const me = await fetch('/api/profiles/me', {
          headers: { Authorization: 'Bearer ' + r.token }
        })
        if (me.ok) {
          const data = await me.json().catch(() => ({})) as { avatarUrl?: string | null }
          if (data.avatarUrl) localStorage.setItem('avatarUrl', data.avatarUrl)
          else localStorage.removeItem('avatarUrl')
        }
      } catch {
      }

      const params = new URLSearchParams(location.search)
      const redirect = params.get('redirect')
      navigate(redirect || '/')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Ошибка входа')
    }
  }

  return (
    <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
      <h1 className="gradient-text" style={{ marginBottom: 24 }}>Вход</h1>
      <form onSubmit={handleSubmit}>
        <input type="text" placeholder="Email или имя пользователя" value={emailOrUserName} onChange={e => setEmailOrUserName(e.target.value)} required style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }} />
        <input type="password" placeholder="Пароль" value={password} onChange={e => setPassword(e.target.value)} required style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }} />
        {error && <p style={{ color: 'var(--gradient-start)', marginBottom: 12 }}>{error}</p>}
        <button type="submit" className="btn-primary" style={{ width: '100%' }}>Войти</button>
      </form>
      <p style={{ marginTop: 16, color: 'var(--text-muted)' }}>
        Нет аккаунта? <Link to="/register" style={{ color: 'var(--gradient-start)' }}>Регистрация</Link>
      </p>
      <p style={{ marginTop: 8, color: 'var(--text-muted)' }}>
        <Link to="/reset-password" style={{ color: 'var(--gradient-start)' }}>Забыли пароль?</Link>
      </p>
    </div>
  )
}
