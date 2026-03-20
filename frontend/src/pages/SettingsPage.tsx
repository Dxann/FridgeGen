import { useEffect, useRef, useState } from 'react'
import { apiGet, apiPost, api } from '../api/client'

type MeResponse = {
  userName: string
  displayName?: string | null
  email?: string | null
  avatarUrl?: string | null
}

export function SettingsPage() {
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const avatarInputRef = useRef<HTMLInputElement | null>(null)

  const [userName, setUserName] = useState('')
  const [displayName, setDisplayName] = useState('')

  const [avatarUrl, setAvatarUrl] = useState<string>('')
  const [avatarUploading, setAvatarUploading] = useState(false)

  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [email, setEmail] = useState('')

  useEffect(() => {
    apiGet<MeResponse>('/profiles/me')
      .then((r) => {
        setUserName(r.userName)
        setDisplayName(r.displayName || '')
        setEmail(r.email || '')
        setAvatarUrl(r.avatarUrl || '')
        if (r.avatarUrl) localStorage.setItem('avatarUrl', r.avatarUrl)
      })
      .catch((e) => setError(e instanceof Error ? e.message : 'Ошибка загрузки'))
      .finally(() => setLoading(false))
  }, [])

  const cropToSquare = async (file: File): Promise<File> => {
    const img = new Image()
    const url = URL.createObjectURL(file)
    try {
      await new Promise<void>((resolve, reject) => {
        img.onload = () => resolve()
        img.onerror = () => reject(new Error('Не удалось загрузить изображение'))
        img.src = url
      })

      const size = Math.min(img.width, img.height)
      const sx = Math.floor((img.width - size) / 2)
      const sy = Math.floor((img.height - size) / 2)

      const canvas = document.createElement('canvas')
      canvas.width = 512
      canvas.height = 512
      const ctx = canvas.getContext('2d')
      if (!ctx) throw new Error('Canvas not supported')

      ctx.drawImage(img, sx, sy, size, size, 0, 0, canvas.width, canvas.height)

      const blob: Blob = await new Promise((resolve, reject) => {
        canvas.toBlob((b) => (b ? resolve(b) : reject(new Error('Не удалось обработать изображение'))), 'image/jpeg', 0.9)
      })

      return new File([blob], 'avatar.jpg', { type: 'image/jpeg' })
    } finally {
      URL.revokeObjectURL(url)
    }
  }

  const uploadAvatar = async (file: File) => {
    setError('')
    setSuccess('')

    const ext = (file.name.split('.').pop() || '').toLowerCase()
    if (!['jpg', 'jpeg', 'png', 'webp', 'heic', 'heif'].includes(ext)) {
      setError('Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif')
      return
    }
    if (file.size > 10 * 1024 * 1024) {
      setError('Файл слишком большой. Максимум 10MB')
      return
    }

    setAvatarUploading(true)
    try {
      const token = localStorage.getItem('token')
      if (!token) throw new Error('Не авторизован')

      const cropped = await cropToSquare(file)
      const fd = new FormData()
      fd.append('avatar', cropped)
      const res = await fetch('/api/profiles/me/avatar', {
        method: 'POST',
        headers: { Authorization: 'Bearer ' + token },
        body: fd
      })
      if (!res.ok) {
        const data = await res.json().catch(() => ({})) as { error?: string }
        throw new Error(data.error || 'Ошибка загрузки аватара')
      }
      const data = await res.json() as { avatarUrl?: string }
      const next = data.avatarUrl || ''
      setAvatarUrl(next)
      if (next) localStorage.setItem('avatarUrl', next)
      setSuccess('Аватар обновлён')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Ошибка загрузки аватара')
    } finally {
      setAvatarUploading(false)
    }
  }

  const saveProfile = async () => {
    setError('')
    setSuccess('')
    setSaving(true)
    try {
      await api('/profiles/me', {
        method: 'PUT',
        body: JSON.stringify({ userName, displayName, email })
      })
      setSuccess('Настройки профиля сохранены')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Ошибка сохранения')
    } finally {
      setSaving(false)
    }
  }

  const changePassword = async () => {
    setError('')
    setSuccess('')
    if (!currentPassword || !newPassword) {
      setError('Заполните текущий и новый пароль')
      return
    }
    if (newPassword !== confirmPassword) {
      setError('Пароли не совпадают')
      return
    }

    setSaving(true)
    try {
      await apiPost('/profiles/me/change-password', { currentPassword, newPassword })
      setSuccess('Пароль изменён')
      setCurrentPassword('')
      setNewPassword('')
      setConfirmPassword('')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Ошибка смены пароля')
    } finally {
      setSaving(false)
    }
  }

  if (loading) return <div style={{ maxWidth: 720, margin: '48px auto', padding: 24 }}>Загрузка...</div>

  return (
    <div style={{ maxWidth: 720, margin: '48px auto', padding: 24 }}>
      <h1 className="gradient-text" style={{ marginBottom: 24 }}>Настройки</h1>

      {error && <div style={{ marginBottom: 16, color: 'var(--gradient-start)' }}>{error}</div>}
      {success && <div style={{ marginBottom: 16, color: 'var(--text)' }}>{success}</div>}

      <div style={{ border: '1px solid var(--border)', borderRadius: 12, padding: 16, marginBottom: 16 }}>
        <h2 style={{ marginTop: 0, marginBottom: 12 }}>Профиль</h2>

        <div style={{ display: 'flex', gap: 16, alignItems: 'center', marginBottom: 12 }}>
          <div style={{ width: 72, height: 72, borderRadius: '50%', overflow: 'hidden', border: '1px solid var(--border)', background: 'var(--bg)' }}>
            <img
              src={avatarUrl || '/icons/default-avatar.svg'}
              alt="Аватар"
              style={{ width: '100%', height: '100%', objectFit: 'cover' }}
            />
          </div>
          <div>
            <input
              ref={avatarInputRef}
              type="file"
              accept=".jpg,.jpeg,.png,.webp,.heic,.heif,image/jpeg,image/png,image/webp,image/heic,image/heif"
              onChange={(e) => {
                const f = e.target.files?.[0]
                if (f) uploadAvatar(f)
                e.currentTarget.value = ''
              }}
              style={{ display: 'none' }}
              disabled={avatarUploading}
            />

            <button
              className="btn-outline"
              type="button"
              disabled={avatarUploading}
              onClick={() => avatarInputRef.current?.click()}
            >
              {avatarUploading ? 'Загрузка...' : 'Изменить аватар'}
            </button>
            <div style={{ marginTop: 6, color: 'var(--text-muted)', fontSize: 12 }}>
              Аватар будет обрезан по центру под круг
            </div>
          </div>
        </div>

        <label style={{ display: 'block', marginBottom: 6 }}>Имя пользователя (логин)</label>
        <input
          type="text"
          value={userName}
          onChange={(e) => setUserName(e.target.value)}
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />

        <label style={{ display: 'block', marginBottom: 6 }}>Имя (показывается всем)</label>
        <input
          type="text"
          value={displayName}
          onChange={(e) => setDisplayName(e.target.value.slice(0, 25))}
          placeholder="Если пусто — будет показан логин"
          maxLength={25}
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />
        <div style={{ fontSize: '0.85em', color: 'var(--text-muted)', marginBottom: 8 }}>
          {displayName.length}/25 символов
        </div>

        <label style={{ display: 'block', marginBottom: 6 }}>Email</label>
        <input
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />

        <button className="btn-primary" onClick={saveProfile} disabled={saving}>
          {saving ? 'Сохранение...' : 'Сохранить'}
        </button>
      </div>

      <div style={{ border: '1px solid var(--border)', borderRadius: 12, padding: 16 }}>
        <h2 style={{ marginTop: 0, marginBottom: 12 }}>Пароль</h2>

        <label style={{ display: 'block', marginBottom: 6 }}>Текущий пароль</label>
        <input
          type="password"
          value={currentPassword}
          onChange={(e) => setCurrentPassword(e.target.value)}
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />

        <label style={{ display: 'block', marginBottom: 6 }}>Новый пароль</label>
        <input
          type="password"
          value={newPassword}
          onChange={(e) => setNewPassword(e.target.value)}
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />

        <label style={{ display: 'block', marginBottom: 6 }}>Повтор нового пароля</label>
        <input
          type="password"
          value={confirmPassword}
          onChange={(e) => setConfirmPassword(e.target.value)}
          style={{ width: '100%', padding: 12, marginBottom: 12, borderRadius: 8, border: '1px solid var(--border)' }}
        />

        <button className="btn-primary" onClick={changePassword} disabled={saving}>
          {saving ? 'Сохранение...' : 'Изменить пароль'}
        </button>
      </div>
    </div>
  )
}
