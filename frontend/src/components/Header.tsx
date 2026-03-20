import { Link, useNavigate } from 'react-router-dom'
import { useEffect, useRef, useState } from 'react'
import { useAuth } from '../hooks/useAuth'
import { SiteLogo } from './SiteLogo'
import './Header.css'

type NotificationDto = {
  id: string
  type: number
  title: string
  message?: string | null
  relatedRecipeId?: string | null
  relatedUserId?: string | null
  isRead: boolean
  createdAt: string
}

export function Header() {
  const { token, userName, logout } = useAuth()
  const navigate = useNavigate()
  const [search, setSearch] = useState('')
  const [accountOpen, setAccountOpen] = useState(false)
  const [notifOpen, setNotifOpen] = useState(false)
  const [notifications, setNotifications] = useState<NotificationDto[]>([])
  const [notificationsLoaded, setNotificationsLoaded] = useState(false)

  const avatarUrl = localStorage.getItem('avatarUrl')

  const accountRef = useRef<HTMLDivElement | null>(null)
  const notifRef = useRef<HTMLDivElement | null>(null)

  useEffect(() => {
    const onDown = (e: MouseEvent) => {
      const t = e.target as Node
      if (accountOpen && accountRef.current && !accountRef.current.contains(t)) setAccountOpen(false)
      if (notifOpen && notifRef.current && !notifRef.current.contains(t)) setNotifOpen(false)
    }
    document.addEventListener('mousedown', onDown)
    return () => document.removeEventListener('mousedown', onDown)
  }, [accountOpen, notifOpen])

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault()
    if (search.trim()) navigate(`/?search=${encodeURIComponent(search.trim())}`)
  }

  const unreadCount = notifications.filter(n => !n.isRead).length

  const fetchNotifications = async () => {
    if (!token) return
    const res = await fetch('/api/notifications?page=1&pageSize=20', {
      headers: { Authorization: 'Bearer ' + token }
    })
    if (!res.ok) return
    const data = await res.json() as { notifications?: NotificationDto[] }
    setNotifications(Array.isArray(data.notifications) ? data.notifications : [])
    setNotificationsLoaded(true)
  }

  useEffect(() => {
    if (!token) {
      setNotifications([])
      setNotificationsLoaded(false)
      return
    }

    let cancelled = false
    const refresh = async () => {
      if (cancelled) return
      await fetchNotifications()
    }

    refresh()

    const id = window.setInterval(refresh, 30000)
    const onFocus = () => refresh()
    const onVisibility = () => {
      if (document.visibilityState === 'visible') refresh()
    }

    window.addEventListener('focus', onFocus)
    document.addEventListener('visibilitychange', onVisibility)

    return () => {
      cancelled = true
      window.clearInterval(id)
      window.removeEventListener('focus', onFocus)
      document.removeEventListener('visibilitychange', onVisibility)
    }
  }, [token])

  const markNotificationRead = async (id: string) => {
    if (!token) return
    const res = await fetch(`/api/notifications/${id}/read`, {
      method: 'POST',
      headers: { Authorization: 'Bearer ' + token }
    })
    if (!res.ok) return
    setNotifications(prev => prev.map(n => (n.id === id ? { ...n, isRead: true } : n)))
  }

  const markAllNotificationsRead = async () => {
    if (!token) return
    const res = await fetch('/api/notifications/read-all', {
      method: 'POST',
      headers: { Authorization: 'Bearer ' + token }
    })
    if (!res.ok) return
    setNotifications(prev => prev.map(n => ({ ...n, isRead: true })))
  }

  const clearNotifications = async () => {
    if (!token) return
    if (unreadCount > 0) return
    const res = await fetch('/api/notifications/clear', {
      method: 'DELETE',
      headers: { Authorization: 'Bearer ' + token }
    })
    if (!res.ok) return
    setNotifications([])
  }

  return (
    <header className="header">
      <div className="header-inner">
        {/* Лого слева */}
        <Link to="/" className="logo" style={{ display: 'flex', alignItems: 'center', textDecoration: 'none' }}>
          <SiteLogo width={32} height={32} />
           <span className="gradient-text" style={{ marginLeft: '8px' }}>CookGen</span>
        </Link>

        {/* Поиск по центру */}
        <form className="header-search" onSubmit={handleSearch}>
          <input
            type="search"
            placeholder="Поиск рецептов по названию"
            value={search}
            onChange={e => setSearch(e.target.value)}
            className="header-search-input"
          />
          <button type="submit" className="header-search-btn" aria-label="Искать" />
        </form>

        {/* Правая часть */}
        <nav className="header-nav">
          <Link
            to={token ? '/add-recipe' : `/login?redirect=${encodeURIComponent('/add-recipe')}`}
            className="btn-primary header-btn"
            style={{ marginRight: '16px' }}
          >
            Добавить рецепт
          </Link>
          
          {token && (
            <Link to="/subscriptions" className="header-link" style={{ marginRight: '16px' }}>
              Подписки
            </Link>
          )}
          
          {token && (
            <div ref={notifRef} className="header-notif-wrap" style={{ marginRight: '16px' }}>
              <button
                className="header-icon"
                onClick={async () => {
                  const next = !notifOpen
                  setNotifOpen(next)
                  if (next && !notificationsLoaded) await fetchNotifications()
                }}
                aria-label="Уведомления"
              >
                <img src="/icons/notifications.svg" alt="" />
                {unreadCount > 0 && <span className="header-notif-badge" />}
              </button>

              {notifOpen && (
                <div className="header-notif-dropdown">
                  <div className="header-notif-header">
                    <div className="header-notif-title">Уведомления</div>
                    <div className="header-notif-actions">
                      <button
                        type="button"
                        className="header-notif-action"
                        onClick={() => markAllNotificationsRead()}
                        disabled={notifications.length === 0 || unreadCount === 0}
                      >
                        Прочитать все
                      </button>
                      <button
                        type="button"
                        className={`header-notif-action ${unreadCount > 0 ? 'is-disabled' : ''}`}
                        onClick={() => clearNotifications()}
                        disabled={notifications.length === 0 || unreadCount > 0}
                        title={unreadCount > 0 ? 'Сначала прочитайте все уведомления' : 'Очистить уведомления'}
                      >
                        Очистить
                      </button>
                    </div>
                  </div>
                  {notifications.length === 0 ? (
                    <div className="header-notif-empty">Новых уведомлений нет</div>
                  ) : (
                    <div className="header-notif-list">
                      {notifications.slice(0, 10).map((n) => (
                        <div key={n.id} className={`header-notif-item ${n.isRead ? 'is-read' : 'is-unread'}`}>
                          <div className="header-notif-item-main">
                            <div className="header-notif-item-title">{n.title}</div>
                            {n.message && <div className="header-notif-item-message">{n.message}</div>}
                            <div className="header-notif-item-time">{new Date(n.createdAt).toLocaleString()}</div>
                          </div>
                          {!n.isRead && (
                            <button
                              className="header-notif-mark"
                              onClick={() => markNotificationRead(n.id)}
                              aria-label="Отметить прочитанным"
                              title="Отметить прочитанным"
                            >
                              ✓
                            </button>
                          )}
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              )}
            </div>
          )}

          <div className="header-account-wrap">
            <div ref={accountRef}>
            <button
              className="header-account-btn"
              onClick={() => setAccountOpen(!accountOpen)}
              aria-expanded={accountOpen}
            >
              {token ? (
                <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                  <span>{userName || 'Аккаунт'}</span>
                  <div className="header-avatar">
                    <img 
                      src={avatarUrl || "/icons/default-avatar.svg"} 
                      alt="Аватар"
                      style={{ width: '100%', height: '100%', objectFit: 'cover' }}
                    />
                  </div>
                </div>
              ) : (
                'Войти'
              )}
            </button>
            
            {accountOpen && (
              <div className="header-dropdown">
                {token ? (
                  <>
                    <Link to={`/profile/${userName}`} onClick={() => setAccountOpen(false)}>Профиль</Link>
                    <Link to="/settings" onClick={() => setAccountOpen(false)}>Настройки</Link>
                    <Link to="/favorites" onClick={() => setAccountOpen(false)}>Избранное</Link>
                    <button onClick={() => { logout(); setAccountOpen(false) }}>Выйти</button>
                  </>
                ) : (
                  <>
                    <Link to="/login" onClick={() => setAccountOpen(false)}>Вход</Link>
                    <Link to="/register" onClick={() => setAccountOpen(false)}>Регистрация</Link>
                  </>
                )}
              </div>
            )}
            </div>
          </div>
        </nav>
      </div>
    </header>
  )
}
