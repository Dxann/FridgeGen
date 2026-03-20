import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { ConfirmationCodeInput } from '../components/ConfirmationCodeInput'

type ResetStep = 'email' | 'code' | 'new-password'

interface ResetData {
  email: string
  newPassword: string
  confirmationCode: string
}

export function PasswordResetPage() {
  const [step, setStep] = useState<ResetStep>('email')
  const [resetData, setResetData] = useState<ResetData>({
    email: '',
    newPassword: '',
    confirmationCode: ''
  })
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()

  const handleEmailSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!resetData.email) {
      setError('Введите email')
      return
    }

    setLoading(true)
    setError('')

    try {
      const response = await fetch('/api/confirmation/send-password-reset-code', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: resetData.email })
      })

      const data = await response.json()

      if (response.ok) {
        setStep('code')
      } else {
        setError(data.error || 'Ошибка при отправке кода')
      }
    } catch (err) {
      setError('Ошибка сети. Попробуйте еще раз.')
    } finally {
      setLoading(false)
    }
  }

  const handleCodeVerified = (code: string) => {
    setResetData(prev => ({ ...prev, confirmationCode: code }))
    setStep('new-password')
    setError('')
  }

  const handlePasswordReset = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!resetData.newPassword) {
      setError('Введите новый пароль')
      return
    }

    if (resetData.newPassword.length < 6) {
      setError('Пароль должен содержать минимум 6 символов')
      return
    }

    setLoading(true)
    setError('')

    try {
      const response = await fetch('/api/auth/reset-password', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          email: resetData.email,
          newPassword: resetData.newPassword,
          confirmationCode: resetData.confirmationCode
        })
      })

      const data = await response.json()

      if (response.ok) {
        navigate('/login?message=password-reset-success')
      } else {
        setError(data.error || 'Ошибка при сбросе пароля')
      }
    } catch (err) {
      setError('Ошибка сети. Попробуйте еще раз.')
    } finally {
      setLoading(false)
    }
  }

  const handleBackToEmail = () => {
    setStep('email')
    setError('')
  }

  const handleBackToCode = () => {
    setStep('code')
    setError('')
  }

  if (step === 'code') {
    return (
      <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
        <ConfirmationCodeInput
          email={resetData.email}
          type="password-reset"
          onVerified={handleCodeVerified}
          onBack={handleBackToEmail}
          buttonText="Подтвердить код"
          description="Введите 6-значный код, отправленный на вашу почту"
        />
      </div>
    )
  }

  if (step === 'new-password') {
    return (
      <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
        <div style={{ marginBottom: 16 }}>
          <button 
            onClick={handleBackToCode}
            style={{ 
              background: 'none', 
              border: 'none', 
              color: '#6b7280', 
              cursor: 'pointer', 
              marginBottom: 16,
              fontSize: 14
            }}
          >
            ← Назад
          </button>
        </div>

        <h1 className="gradient-text" style={{ marginBottom: 24 }}>Новый пароль</h1>
        <form onSubmit={handlePasswordReset}>
          <div style={{ marginBottom: 16 }}>
            <label style={{ 
              display: 'block', 
              marginBottom: 6, 
              fontSize: 14, 
              fontWeight: 500,
              color: '#374151'
            }}>
              Новый пароль
            </label>
            <input 
              type="password" 
              placeholder="Новый пароль"
              value={resetData.newPassword}
              onChange={(e) => setResetData(prev => ({ ...prev, newPassword: e.target.value }))}
              required
              style={{ 
                width: '100%', 
                padding: 12, 
                marginBottom: 12, 
                borderRadius: 8, 
                border: '1px solid var(--border)' 
              }}
            />
          </div>

          {error && (
            <p style={{ color: 'var(--gradient-start)', marginBottom: 12 }}>{error}</p>
          )}

          <button
            type="submit"
            disabled={loading}
            style={{
              width: '100%',
              padding: 12,
              backgroundColor: loading ? '#9ca3af' : 'linear-gradient(135deg, #F54B64, #F78361)',
              color: 'white',
              border: 'none',
              borderRadius: 8,
              fontSize: 16,
              fontWeight: 500,
              cursor: loading ? 'not-allowed' : 'pointer',
              transition: 'background-color 0.2s ease',
              marginBottom: 16
            }}
          >
            {loading ? 'Сохранение...' : 'Сохранить новый пароль'}
          </button>
        </form>

        <div style={{ textAlign: 'center' }}>
          <p style={{ margin: 0, color: 'var(--text-muted)' }}>
            Вспомнили пароль?{' '}
            <Link 
              to="/login" 
              style={{ color: 'var(--gradient-start)' }}
            >
              Войти
            </Link>
          </p>
        </div>
      </div>
    )
  }

  return (
    <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
      <h1 className="gradient-text" style={{ marginBottom: 24 }}>Восстановление пароля</h1>
      <form onSubmit={handleEmailSubmit}>
        <input 
          type="email" 
          placeholder="Email" 
          value={resetData.email}
          onChange={(e) => setResetData(prev => ({ ...prev, email: e.target.value }))}
          required 
          style={{ 
            width: '100%', 
            padding: 12, 
            marginBottom: 12, 
            borderRadius: 8, 
            border: '1px solid var(--border)' 
          }} 
        />

        {error && (
          <p style={{ color: 'var(--gradient-start)', marginBottom: 12 }}>{error}</p>
        )}

        <button 
          type="submit" 
          className="btn-primary" 
          disabled={loading}
          style={{ width: '100%' }}
        >
          {loading ? 'Отправка...' : 'Отправить код'}
        </button>
      </form>

      <div style={{ textAlign: 'center', marginTop: 16 }}>
        <p style={{ margin: 0, color: 'var(--text-muted)' }}>
          Вспомнили пароль?{' '}
          <Link 
            to="/login" 
            style={{ color: 'var(--gradient-start)' }}
          >
            Войти
          </Link>
        </p>
      </div>
    </div>
  )
}
