import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { ConfirmationCodeInput } from '../components/ConfirmationCodeInput'

type RegistrationStep = 'form' | 'confirmation'

interface FormData {
  email: string
  userName: string
  password: string
  acceptTerms: boolean
}

export function RegistrationPage() {
  const [step, setStep] = useState<RegistrationStep>('form')
  const [formData, setFormData] = useState<FormData>({
    email: '',
    userName: '',
    password: '',
    acceptTerms: false
  })
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const navigate = useNavigate()

  const handleInputChange = (field: keyof FormData, value: string | boolean) => {
    setFormData(prev => ({ ...prev, [field]: value }))
    if (error) setError('')
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!formData.email || !formData.userName || !formData.password) {
      setError('Заполните все поля')
      return
    }

    if (!formData.acceptTerms) {
      setError('Необходимо принять условия пользовательского соглашения')
      return
    }

    if (formData.password.length < 6) {
      setError('Пароль должен содержать минимум 6 символов')
      return
    }

    setLoading(true)
    setError('')

    try {
      // Сначала отправляем код подтверждения
      const response = await fetch('/api/confirmation/send-registration-code', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: formData.email })
      })

      const data = await response.json()

      if (response.ok) {
        setStep('confirmation')
      } else {
        setError(data.error || 'Ошибка при отправке кода подтверждения')
      }
    } catch (err) {
      setError('Ошибка сети. Попробуйте еще раз.')
    } finally {
      setLoading(false)
    }
  }

  const handleCodeVerified = async (code: string) => {
    setLoading(true)
    setError('')

    try {
      // После подтверждения кода регистрируем пользователя
      const response = await fetch('/api/auth/register', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          email: formData.email,
          userName: formData.userName,
          password: formData.password,
          acceptTerms: formData.acceptTerms,
          confirmationCode: code
        })
      })

      const data = await response.json()

      if (response.ok) {
        navigate('/login?message=registration-success')
      } else {
        setError(data.error || 'Ошибка при регистрации')
        setStep('form') // Возвращаем к форме регистрации
      }
    } catch (err) {
      setError('Ошибка сети. Попробуйте еще раз.')
      setStep('form')
    } finally {
      setLoading(false)
    }
  }

  const handleBackToForm = () => {
    setStep('form')
    setError('')
  }

  if (step === 'confirmation') {
    return (
      <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
        <ConfirmationCodeInput
          email={formData.email}
          type="registration"
          onVerified={handleCodeVerified}
          onBack={handleBackToForm}
          buttonText="Завершить регистрацию"
          description="Введите 6-значный код, отправленный на вашу почту для завершения регистрации"
        />
      </div>
    )
  }

  return (
    <div style={{ maxWidth: 400, margin: '48px auto', padding: 24 }}>
      <h1 className="gradient-text" style={{ marginBottom: 24 }}>Регистрация</h1>
      <form onSubmit={handleSubmit}>
        <input 
          type="email" 
          placeholder="Email" 
          value={formData.email}
          onChange={(e) => handleInputChange('email', e.target.value)}
          required 
          style={{ 
            width: '100%', 
            padding: 12, 
            marginBottom: 12, 
            borderRadius: 8, 
            border: '1px solid var(--border)' 
          }} 
        />
        <input 
          type="text" 
          placeholder="Имя пользователя" 
          value={formData.userName}
          onChange={(e) => handleInputChange('userName', e.target.value)}
          required 
          style={{ 
            width: '100%', 
            padding: 12, 
            marginBottom: 12, 
            borderRadius: 8, 
            border: '1px solid var(--border)' 
          }} 
        />
        <input 
          type="password" 
          placeholder="Пароль (минимум 6 символов)" 
          value={formData.password}
          onChange={(e) => handleInputChange('password', e.target.value)}
          required 
          minLength={6}
          style={{ 
            width: '100%', 
            padding: 12, 
            marginBottom: 12, 
            borderRadius: 8, 
            border: '1px solid var(--border)' 
          }} 
        />
        
        <label style={{ 
          display: 'flex', 
          alignItems: 'flex-start', 
          gap: 8, 
          marginBottom: 16,
          fontSize: 14,
          color: 'var(--text-muted)'
        }}>
          <input 
            type="checkbox" 
            checked={formData.acceptTerms} 
            onChange={(e) => handleInputChange('acceptTerms', e.target.checked)}
            style={{ marginTop: 2 }}
          />
          <span>
            Принимаю условия{' '}
            <a 
              href="https://cookgen.ru/agreement" 
              target="_blank" 
              rel="noopener noreferrer" 
              style={{ color: 'var(--gradient-start)', textDecoration: 'none' }}
            >
              пользовательского соглашения
            </a>
          </span>
        </label>

        {error && <p style={{ color: 'var(--gradient-start)', marginBottom: 12 }}>{error}</p>}
        
        <button 
          type="submit" 
          className="btn-primary" 
          style={{ width: '100%' }}
          disabled={loading}
        >
          {loading ? 'Отправка кода...' : 'Продолжить'}
        </button>
      </form>
      
      <p style={{ marginTop: 16, color: 'var(--text-muted)' }}>
        Уже есть аккаунт? <Link to="/login" style={{ color: 'var(--gradient-start)' }}>Войти</Link>
      </p>
    </div>
  )
}
