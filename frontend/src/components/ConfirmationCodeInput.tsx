import { useState, useEffect } from 'react'

interface ConfirmationCodeInputProps {
  email: string
  type: 'registration' | 'password-reset' | 'email-change'
  onVerified: (code: string) => void
  onBack?: () => void
  buttonText?: string
  description?: string
}

export function ConfirmationCodeInput({ 
  email, 
  type, 
  onVerified, 
  onBack,
  buttonText = "Подтвердить",
  description = "Введите 6-значный код, отправленный на вашу почту"
}: ConfirmationCodeInputProps) {
  const [code, setCode] = useState<string[]>(['', '', '', '', '', ''])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [timeLeft, setTimeLeft] = useState(300) // 5 минут в секундах
  const [canResend, setCanResend] = useState(false)
  const [resendLoading, setResendLoading] = useState(false)

  // Таймер обратного отсчета
  useEffect(() => {
    if (timeLeft > 0) {
      const timer = setTimeout(() => setTimeLeft(timeLeft - 1), 1000)
      return () => clearTimeout(timer)
    } else {
      setCanResend(true)
    }
  }, [timeLeft])

  // Форматирование времени
  const formatTime = (seconds: number) => {
    const minutes = Math.floor(seconds / 60)
    const remainingSeconds = seconds % 60
    return `${minutes}:${remainingSeconds.toString().padStart(2, '0')}`
  }

  // Обработка ввода кода
  const handleInputChange = (index: number, value: string) => {
    if (value.length > 1) {
      // Если вставили весь код
      const digits = value.slice(0, 6).split('')
      const newCode = [...code]
      digits.forEach((digit, i) => {
        if (i < 6) newCode[i] = digit
      })
      setCode(newCode)
      
      // Автоподтверждение если все цифры введены
      if (digits.length === 6) {
        setTimeout(() => handleVerify(digits.join('')), 100)
      }
    } else {
      const newCode = [...code]
      newCode[index] = value
      setCode(newCode)
      
      // Переход к следующему полю
      if (value && index < 5) {
        const nextInput = document.getElementById(`code-input-${index + 1}`) as HTMLInputElement
        nextInput?.focus()
      }
    }
  }

  // Обработка нажатия Backspace
  const handleKeyDown = (index: number, e: React.KeyboardEvent) => {
    if (e.key === 'Backspace' && !code[index] && index > 0) {
      const prevInput = document.getElementById(`code-input-${index - 1}`) as HTMLInputElement
      prevInput?.focus()
    }
  }

  // Вставка из буфера обмена
  const handlePaste = (e: React.ClipboardEvent) => {
    e.preventDefault()
    const pastedData = e.clipboardData.getData('text')
    const digits = pastedData.replace(/\D/g, '').slice(0, 6)
    
    if (digits.length === 6) {
      const newCode: string[] = digits.split('')
      setCode(newCode)
      setTimeout(() => handleVerify(digits), 100)
    }
  }

  // Проверка кода
  const handleVerify = async (codeToVerify?: string) => {
    const verifyCode = codeToVerify || code.join('')
    
    if (verifyCode.length !== 6) {
      setError('Введите все 6 цифр кода')
      return
    }

    setLoading(true)
    setError('')

    try {
      const endpoint = type === 'registration' 
        ? '/api/confirmation/verify-registration-code'
        : type === 'password-reset'
        ? '/api/confirmation/verify-password-reset-code'
        : '/api/confirmation/verify-email-change-code'

      const response = await fetch(endpoint, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, code: verifyCode })
      })

      const data = await response.json()

      if (response.ok) {
        onVerified(verifyCode);
      } else {
        setError(data.error || 'Неверный код подтверждения')
      }
    } catch (err) {
      setError('Ошибка при проверке кода. Попробуйте еще раз.')
    } finally {
      setLoading(false)
    }
  }

  // Повторная отправка кода
  const handleResend = async () => {
    if (!canResend) return

    setResendLoading(true)
    setError('')

    try {
      const endpoint = type === 'registration' 
        ? '/api/confirmation/send-registration-code'
        : type === 'password-reset'
        ? '/api/confirmation/send-password-reset-code'
        : '/api/confirmation/send-email-change-code'

      const response = await fetch(endpoint, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email })
      })

      const data = await response.json()

      if (response.ok) {
        setTimeLeft(300)
        setCanResend(false)
        setCode(['', '', '', '', '', ''])
        setError('')
      } else {
        setError(data.error || 'Ошибка при отправке кода')
      }
    } catch (err) {
      setError('Ошибка при отправке кода. Попробуйте еще раз.')
    } finally {
      setResendLoading(false)
    }
  }

  return (
    <div style={{ maxWidth: 400, margin: '0 auto', padding: 24 }}>
      {onBack && (
        <button 
          onClick={onBack}
          style={{ 
            background: 'none', 
            border: 'none', 
            color: '#6b7280', 
            cursor: 'pointer', 
            marginBottom: 24,
            fontSize: 14,
            display: 'flex',
            alignItems: 'center',
            gap: 4
          }}
        >
          ← Назад
        </button>
      )}

      <div style={{ textAlign: 'center', marginBottom: 32 }}>
        <h2 style={{ margin: '0 0 8px 0', color: '#1f2937', fontSize: 24 }}>
          Подтверждение почты
        </h2>
        <p style={{ margin: '0 0 16px 0', color: '#6b7280', fontSize: 14 }}>
          {description}
        </p>
        <p style={{ margin: 0, color: '#F54B64', fontSize: 14, fontWeight: 500 }}>
          {email}
        </p>
      </div>

      <div style={{ marginBottom: 24 }}>
        <div style={{ 
          display: 'flex', 
          gap: 8, 
          justifyContent: 'center',
          marginBottom: 16
        }}>
          {code.map((digit, index) => (
            <input
              key={index}
              id={`code-input-${index}`}
              type="text"
              inputMode="numeric"
              pattern="[0-9]*"
              maxLength={1}
              value={digit}
              onChange={(e) => handleInputChange(index, e.target.value)}
              onKeyDown={(e) => handleKeyDown(index, e)}
              onPaste={index === 0 ? handlePaste : undefined}
              style={{
                width: 45,
                height: 50,
                textAlign: 'center',
                fontSize: 20,
                fontWeight: 600,
                border: `2px solid ${error ? '#ef4444' : digit ? '#F54B64' : '#d1d5db'}`,
                borderRadius: 8,
                outline: 'none',
                transition: 'all 0.2s ease',
                backgroundColor: '#ffffff'
              }}
              autoFocus={index === 0}
            />
          ))}
        </div>

        {error && (
          <div style={{
            color: '#ef4444',
            fontSize: 14,
            textAlign: 'center',
            marginBottom: 16,
            padding: 8,
            backgroundColor: '#fef2f2',
            borderRadius: 6,
            border: '1px solid #fecaca'
          }}>
            {error}
          </div>
        )}

        <button
          onClick={() => handleVerify()}
          disabled={loading || code.join('').length !== 6}
          style={{
            width: '100%',
            padding: 12,
            background: loading || code.join('').length !== 6 
              ? '#9ca3af' 
              : 'linear-gradient(135deg, #F54B64, #F78361)',
            color: 'white',
            border: 'none',
            borderRadius: 8,
            fontSize: 16,
            fontWeight: 500,
            cursor: loading || code.join('').length !== 6 ? 'not-allowed' : 'pointer',
            transition: 'all 0.2s ease',
            boxShadow: '0 2px 4px rgba(245, 75, 100, 0.2)'
          }}
          onMouseEnter={(e) => {
            if (!loading && code.join('').length === 6) {
              e.currentTarget.style.transform = 'translateY(-1px)';
              e.currentTarget.style.boxShadow = '0 4px 8px rgba(245, 75, 100, 0.3)';
            }
          }}
          onMouseLeave={(e) => {
            if (!loading && code.join('').length === 6) {
              e.currentTarget.style.transform = 'translateY(0)';
              e.currentTarget.style.boxShadow = '0 2px 4px rgba(245, 75, 100, 0.2)';
            }
          }}
        >
          {loading ? 'Проверка...' : buttonText}
        </button>
      </div>

      <div style={{ textAlign: 'center' }}>
        {timeLeft > 0 ? (
          <p style={{ margin: 0, color: '#6b7280', fontSize: 14 }}>
            Отправить код повторно через: <span style={{ fontWeight: 500 }}>{formatTime(timeLeft)}</span>
          </p>
        ) : (
          <button
            onClick={handleResend}
            disabled={resendLoading}
            style={{
              background: 'none',
              border: 'none',
              color: resendLoading ? '#9ca3af' : '#F54B64',
              cursor: resendLoading ? 'not-allowed' : 'pointer',
              fontSize: 14,
              fontWeight: 500,
              textDecoration: 'underline'
            }}
          >
            {resendLoading ? 'Отправка...' : 'Отправить код повторно'}
          </button>
        )}
      </div>
    </div>
  )
}
