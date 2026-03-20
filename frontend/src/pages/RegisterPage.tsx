import { useState, useEffect } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { apiPost, apiGet } from '../api/client'
import { useAuth } from '../hooks/useAuth'

export function RegisterPage() {
  const [email, setEmail] = useState('')
  const [userName, setUserName] = useState('')
  const [password, setPassword] = useState('')
  const [acceptTerms, setAcceptTerms] = useState(false)
  const [agreementUrl, setAgreementUrl] = useState('https://cookgen.ru/agreement')
  const [error, setError] = useState('')
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  useEffect(() => {
    apiGet<{ url: string }>('/sitesettings/user-agreement-url')
      .then((r) => setAgreementUrl(r.url))
      .catch(() => {})
  }, [])

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!acceptTerms) {
      setError('Необходимо принять условия Пользовательского соглашения')
      return
    }
    setError('')
    try {
      const r = await apiPost<{ userId: string; token: string }>('/auth/register', {
        email,
        userName,
        password,
        acceptTerms: true,
      })
      login(r.token, r.userId, userName)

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
      setError(err instanceof Error ? err.message : 'Ошибка регистрации')
    }
  }

  return (
    <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
      <h1 className="gradient-text" style={{ marginBottom: 24 }}>
        Регистрация
      </h1>
      <form onSubmit={handleSubmit}>
        <input
          type="email"
          placeholder="Email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />
        <input
          type="text"
          placeholder="Имя пользователя"
          value={userName}
          onChange={(e) => setUserName(e.target.value)}
          required
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />
        <input
          type="password"
          placeholder="Пароль"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />
        <label style={{ display: 'flex', alignItems: 'flex-start', gap: 8, marginBottom: 16 }}>
          <input type="checkbox" checked={acceptTerms} onChange={(e) => setAcceptTerms(e.target.checked)} />
          <span>
            Нажимая &quot;Продолжить&quot;, вы принимаете условия{' '}
            <a href={agreementUrl} target="_blank" rel="noopener noreferrer" style={{ color: '#F54B64' }}>
              Пользовательского соглашения
            </a>{' '}
            cookgen.ru
          </span>
        </label>
        {error && (
          <p style={{ color: 'var(--gradient-start)', marginBottom: 12 }}>{error}</p>
        )}
        <button type="submit" className="btn-primary" style={{ width: '100%' }}>
          Продолжить
        </button>
      </form>
      <p style={{ marginTop: 16, color: 'var(--text-muted)' }}>
        Есть аккаунт? <Link to="/login" style={{ color: 'var(--gradient-start)' }}>Вход</Link>
      </p>
    </div>
  )
}
